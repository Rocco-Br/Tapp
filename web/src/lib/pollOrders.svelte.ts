import { invalidateAll } from '$app/navigation';
import type { Order } from './orders.js';

export function pollOrders(
	server: () => Order[] | null,
	onRefresh?: (next: Order[] | null, previous: Order[] | null) => void
) {
	let failed = $state(false);
	// navigating replaces `data` even when its orders are the same, which would undo the last refresh
	const loaded = $derived(server());
	let orders = $derived(loaded);
	const active = $derived(loaded !== null);
	let latest = 0;

	async function refresh() {
		if (document.visibilityState !== 'visible') return;
		const request = ++latest;
		const before = loaded;
		try {
			const response = await fetch('/api/orders');
			if (response.status === 401) return void invalidateAll();
			if (!response.ok) throw new Error(response.statusText);
			const next = response.status === 200 ? ((await response.json()) as Order[]) : null;
			// a newer poll or a form action may have loaded fresher orders meanwhile
			if (request !== latest || loaded !== before) return;
			onRefresh?.(next, orders);
			orders = next;
			failed = false;
		} catch {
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
