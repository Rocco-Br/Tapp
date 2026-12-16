<script lang="ts">
	import { onMount } from 'svelte';
	import { invalidateAll } from '$app/navigation';
	import { page } from '$app/state';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import NoEvent from '#lib/components/NoEvent.svelte';
	import OrderProgress from '#lib/components/OrderProgress.svelte';
	import StatusLabel from '#lib/components/StatusLabel.svelte';
	import type { Order } from '#lib/orders.js';
	import { euro } from '#lib/products.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();

	const placed = $derived(page.url.searchParams.get('geplaatst'));
	const isActive = (order: Order) => order.status === 'New' || order.status === 'Preparing';
	let orders = $derived(data.orders);
	const active = $derived(orders?.filter(isActive) ?? []);
	const finished = $derived(orders?.filter((order) => !isActive(order)) ?? []);

	let refreshFailed = $state(false);
	const hasEvent = $derived(orders !== null);

	async function refresh() {
		if (document.visibilityState !== 'visible') return;
		try {
			const response = await fetch('/api/orders');
			if (response.status === 401) return void invalidateAll();
			if (!response.ok) throw new Error(response.statusText);
			orders = response.status === 200 ? ((await response.json()) as Order[]) : null;
			refreshFailed = false;
		} catch {
			refreshFailed = true;
		}
	}

	$effect(() => {
		if (!hasEvent) return;
		const tick = () => void refresh();
		const timer = setInterval(tick, 10_000);
		document.addEventListener('visibilitychange', tick);
		return () => {
			clearInterval(timer);
			document.removeEventListener('visibilitychange', tick);
		};
	});

	// the server cannot know the device time zone, so the browser switches after hydration
	let timeZone = $state<string | undefined>('Europe/Amsterdam');
	onMount(() => (timeZone = undefined));
	const time = $derived(
		new Intl.DateTimeFormat('nl-NL', { hour: '2-digit', minute: '2-digit', timeZone })
	);

	const lineText = (line: Order['lines'][number]) =>
		`${line.quantity}× ${line.productName}${line.optionsText ? ` · ${line.optionsText}` : ''}`;
</script>

<svelte:head>
	<title>Mijn bestellingen · Tapp</title>
</svelte:head>

{#if placed}
	<div class="placed"><Alert variant="ok">Bestelling #{placed} geplaatst</Alert></div>
{/if}

{#if orders === null}
	<NoEvent ordersLink={false} />
{:else}
	<h1>Mijn bestellingen</h1>
	{#if data.event}<p class="muted event">{data.event.name}</p>{/if}

	{#if refreshFailed}
		<div class="refresh">
			<Alert variant="warn">Verversen lukt nu niet. We proberen het zo opnieuw.</Alert>
		</div>
	{/if}

	{#if orders.length === 0}
		<section class="empty">
			<p class="muted">Nog niets besteld. Kies iets uit het menu.</p>
			<Button href="/menu">Naar menu</Button>
		</section>
	{/if}

	{#if active.length}
		<h2 class="section-label">Actief</h2>
		<ul class="active">
			{#each active as order (order.id)}
				<li class="card order">
					<div class="head">
						<h3><span class="sr-only">Bestelling </span>#{order.id}</h3>
						<time class="muted" datetime={order.createdAt}>
							om {time.format(new Date(order.createdAt))}
						</time>
						<span class="status"><StatusLabel status={order.status} /></span>
					</div>
					<OrderProgress status={order.status} />
					<ul class="lines">
						{#each order.lines as line, i (i)}
							<li>{lineText(line)}</li>
						{/each}
					</ul>
					<p class="total">
						<span class="muted">Totaal</span>
						<strong>{euro(order.totalCents)}</strong>
					</p>
				</li>
			{/each}
		</ul>
	{/if}

	{#if finished.length}
		<h2 class="section-label">Afgerond</h2>
		<table class="finished">
			<thead>
				<tr>
					<th scope="col">Bestelling</th>
					<th scope="col">Tijd</th>
					<th scope="col" class="contents">Inhoud</th>
					<th scope="col">Status</th>
					<th scope="col" class="amount">Totaal</th>
				</tr>
			</thead>
			<tbody>
				{#each finished as order (order.id)}
					<tr>
						<th scope="row">#{order.id}</th>
						<td>
							<time class="muted" datetime={order.createdAt}>
								{time.format(new Date(order.createdAt))}
							</time>
						</td>
						<td class="contents muted">{order.lines.map(lineText).join(', ')}</td>
						<td><StatusLabel status={order.status} /></td>
						<td class="amount">{euro(order.totalCents)}</td>
					</tr>
				{/each}
			</tbody>
		</table>
	{/if}
{/if}

<style>
	.placed {
		margin-bottom: 1.5rem;
	}

	h1 {
		margin-bottom: 0.25rem;
	}

	.event {
		margin: 0;
		font-size: var(--size-small);
	}

	.refresh {
		margin-top: 1rem;
	}

	.empty {
		display: grid;
		justify-items: start;
		gap: 1rem;
		margin-top: 2rem;
	}

	.empty p {
		margin: 0;
	}

	.active {
		display: grid;
		gap: 0.75rem;
		align-items: start;
		margin: 0;
		padding: 0;
		list-style: none;
	}

	.order {
		display: grid;
		gap: 1.25rem;
		padding: 1rem;
	}

	.head {
		display: flex;
		align-items: baseline;
		gap: 0.75rem;
	}

	.status {
		margin-left: auto;
	}

	h3 {
		margin: 0;
		font-size: var(--size-h3);
	}

	time {
		font-size: var(--size-small);
	}

	.lines {
		display: grid;
		gap: 0.375rem;
		margin: 0;
		padding: 1rem 0 0;
		border-top: 1px solid var(--color-border);
		list-style: none;
		font-size: var(--size-small);
	}

	.total {
		display: flex;
		justify-content: space-between;
		margin: 0;
		font-size: var(--size-small);
	}

	.finished {
		width: 100%;
		border-spacing: 0;
		font-size: var(--size-small);
	}

	.finished :is(th, td) {
		padding: 0.875rem 0.5rem;
		text-align: left;
		white-space: nowrap;
	}

	.finished :is(th, td):first-child {
		width: 1%;
		padding-left: 1rem;
	}

	.finished :is(th, td):last-child {
		padding-right: 1rem;
	}

	.amount {
		width: 1%;
		font-weight: 700;
		text-align: right;
	}

	@media (max-width: 63.99rem) {
		.finished {
			border-spacing: 0 0.5rem;
			margin-top: -0.5rem;
		}

		thead {
			position: absolute;
			width: 1px;
			height: 1px;
			overflow: hidden;
			clip-path: inset(50%);
		}

		.finished td,
		.finished tbody th {
			border-block: 1px solid var(--color-border);
		}

		.finished tbody th {
			border-left: 1px solid var(--color-border);
			border-radius: var(--radius) 0 0 var(--radius);
		}

		.finished td:last-child {
			border-right: 1px solid var(--color-border);
			border-radius: 0 var(--radius) var(--radius) 0;
		}

		.contents {
			display: none;
		}
	}

	@media (min-width: 64rem) {
		.active {
			grid-template-columns: 1fr 1fr;
			gap: 2rem;
		}

		.order {
			padding: 1rem 1rem 1.25rem;
		}

		.finished {
			border: 1px solid var(--color-border);
			border-radius: var(--radius);
		}

		thead th {
			color: var(--color-muted);
			font-size: var(--size-caption);
		}

		tbody :is(th, td) {
			border-top: 1px solid var(--color-border);
		}

		.contents {
			width: 40%;
			white-space: normal;
		}
	}
</style>
