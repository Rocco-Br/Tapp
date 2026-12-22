import { invalidateAll } from '$app/navigation';
import type { Order } from './orders.js';

export function pollOrders(
	server: () => { event: { id: number } | null; orders: Order[] | null },
	onRefresh?: (next: Order[] | null, previous: Order[] | null) => void
) {
	let failed = $state(false);
	// navigating replaces `data` even when its orders are the same, which would undo the last refresh
	const loaded = $derived(server().orders);
	let orders = $derived(loaded);
	const active = $derived(loaded !== null);
	let started = 0;
	let settled = 0;

	async function refresh() {
		if (document.visibilityState !== 'visible') return;
		const request = ++started;
		const before = loaded;
		// a newer poll or a form action may have loaded fresher orders meanwhile
		const outdated = () => request < settled || loaded !== before;
		try {
			const [response, current] = await Promise.all([
				fetch('/api/orders'),
				fetch('/api/events/current')
			]);
			if (response.status === 401 || current.status === 401) return void invalidateAll();
			if (!response.ok || !current.ok) throw new Error('Refresh failed');
			const next = response.status === 200 ? ((await response.json()) as Order[]) : null;
			const event =
				current.status === 200 ? ((await current.json()) as { id: number }) : null;
			if (outdated()) return;
			settled = request;
			failed = false;
			if (event?.id !== server().event?.id) return void invalidateAll();
			onRefresh?.(next, orders);
			orders = next;
		} catch {
			if (outdated()) return;
			settled = request;
			failed = true;
		}
	}

	$effect(() => {
		if (!active) return;
		const tick = () => void refresh();
		const timer = setInterval(tick, 10_000);
		document.addEventListener('visibilitychange', tick);
		return () => {
			clearInterval(timer);
			document.removeEventListener('visibilitychange', tick);
		};
	});

	return {
		get orders() {
			return orders;
		},
		get failed() {
			return failed;
		}
	};
}
