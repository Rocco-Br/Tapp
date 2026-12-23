<script lang="ts">
	import { onMount } from 'svelte';
	import { page } from '$app/state';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import NoEvent from '#lib/components/NoEvent.svelte';
	import OrderProgress from '#lib/components/OrderProgress.svelte';
	import ProductImage from '#lib/components/ProductImage.svelte';
	import StatusGlass from '#lib/components/StatusGlass.svelte';
	import StatusLabel from '#lib/components/StatusLabel.svelte';
	import type { Order } from '#lib/orders.js';
	import { pollOrders } from '#lib/pollOrders.svelte.js';
	import { euro } from '#lib/products.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();

	const placed = $derived(page.url.searchParams.get('geplaatst'));
	const isActive = (order: Order) => order.status === 'New' || order.status === 'Preparing';
	const poll = pollOrders(() => data);
	const orders = $derived(poll.orders);
	const active = $derived(orders?.filter(isActive) ?? []);
	const finished = $derived(orders?.filter((order) => !isActive(order)) ?? []);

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

<div class="page">
	{#if orders !== null}
		<div>
			<h1>Mijn bestellingen</h1>
			{#if data.event}<p class="muted event">{data.event.name}</p>{/if}
		</div>
	{/if}

	{#if placed}
		<Alert variant="ok">Bestelling #{placed} geplaatst</Alert>
	{/if}

	{#if orders === null}
		<NoEvent />
	{:else}
		{#if poll.failed}
			<Alert variant="warn">Verversen lukt nu niet. We proberen het zo opnieuw.</Alert>
		{/if}

		{#if orders.length === 0}
			<section class="empty on-tint">
				<StatusGlass level="empty" height={130} />
				<p>Nog niets besteld. Kies iets uit het menu.</p>
				<Button href="/menu">Naar menu</Button>
			</section>
		{/if}

		{#if active.length}
			<h2 class="sr-only">Actief</h2>
			<ul class="active">
				{#each active as order (order.id)}
					<li class="order on-tint" class:preparing={order.status === 'Preparing'}>
						<div class="head">
							<h3><span class="sr-only">Bestelling </span>#{order.id}</h3>
							<time datetime={order.createdAt}>
								om {time.format(new Date(order.createdAt))}
							</time>
						</div>
						<OrderProgress status={order.status} />
						<div class="contents">
							<ul class="lines">
								{#each order.lines as line, i (i)}
									<li>
										<ProductImage
											pictureId={line.pictureId}
											category={line.category}
											size={38}
										/>
										<span class="product">
											<strong>{line.quantity}× {line.productName}</strong>
											{#if line.optionsText}
												<span class="options">· {line.optionsText}</span>
											{/if}
										</span>
									</li>
								{/each}
							</ul>
							<p class="total">
								<span class="sr-only">Totaal</span>
								{euro(order.totalCents)}
							</p>
						</div>
					</li>
				{/each}
			</ul>
		{/if}

		{#if finished.length}
			<h2>Afgerond</h2>
			<table>
				<thead>
					<tr>
						<th scope="col">Bestelling</th>
						<th scope="col">Tijd</th>
						<th scope="col">Inhoud</th>
						<th scope="col">Status</th>
						<th scope="col">Totaal</th>
					</tr>
				</thead>
				<tbody>
					{#each finished as order (order.id)}
						<tr>
							<th scope="row">#{order.id}</th>
							<td class="time">
								<time datetime={order.createdAt}>
									{time.format(new Date(order.createdAt))}
								</time>
							</td>
							<td class="summary">{order.lines.map(lineText).join(', ')}</td>
							<td class="status"><StatusLabel status={order.status} /></td>
							<td class="amount">{euro(order.totalCents)}</td>
						</tr>
					{/each}
				</tbody>
			</table>
		{/if}
	{/if}
</div>

<style>
	.page {
		display: grid;
		grid-template-columns: minmax(0, 1fr);
		gap: 0.6875rem;
	}

	h1,
	h2,
	h3,
	p {
		margin: 0;
	}

	h2 {
		margin-top: 0.375rem;
		font-size: var(--size-h3);
	}

	.event {
		display: none;
		margin-top: 0.1875rem;
		font-size: var(--size-small);
		overflow-wrap: anywhere;
	}

	.empty {
		display: flex;
		flex-direction: column;
		align-items: center;
		justify-content: center;
		gap: 1.125rem;
		min-height: calc(100dvh - 3.5rem - var(--tabbar-height) - 4.4375rem);
		margin-top: 0.1875rem;
		padding: 2.5rem 1.75rem;
		border-radius: 2rem;
		background: var(--color-status-new);
		text-align: center;
	}

	.empty p {
		margin-top: 0.5rem;
		font-size: 1.25rem;
		font-weight: 800;
		line-height: 1.35;
	}

	.empty :global(.button) {
		width: auto;
	}

	ul {
		margin: 0;
		padding: 0;
		list-style: none;
	}

	.active {
		display: grid;
		grid-template-columns: repeat(auto-fit, minmax(min(25rem, 100%), 1fr));
		gap: 0.6875rem;
	}

	.order {
		display: flex;
		flex-direction: column;
		gap: 0.75rem;
		padding: 1rem 1.125rem 1.125rem;
		border-radius: var(--radius-panel);
		background: var(--color-status-new);
	}

	.preparing {
		background: var(--color-status-preparing);
	}

	.head {
		display: flex;
		align-items: baseline;
		justify-content: space-between;
	}

	h3 {
		font-size: 1.5rem;
		line-height: 1.1;
	}

	.head time {
		font-size: var(--size-small);
		font-weight: 700;
	}

	.contents {
		display: flex;
		align-items: flex-end;
		justify-content: space-between;
		gap: 0.625rem;
	}

	.lines li {
		display: flex;
		align-items: center;
		gap: 0.75rem;
		min-height: 2.875rem;
		padding: 0.25rem 0;
		line-height: 1.3;
	}

	.product,
	.summary {
		min-width: 0;
		overflow-wrap: anywhere;
	}

	strong {
		font-weight: 900;
	}

	.options {
		color: var(--color-muted);
		font-size: var(--size-label);
		font-weight: 700;
	}

	.total {
		font-size: 1.125rem;
		font-weight: 900;
		line-height: 2.875rem;
		white-space: nowrap;
	}

	tbody th {
		font-weight: 900;
		text-align: left;
	}

	.amount {
		font-weight: 800;
		text-align: right;
		white-space: nowrap;
	}

	@media (max-width: 63.99rem) {
		table,
		tbody {
			display: block;
		}

		thead {
			position: absolute;
			width: 1px;
			height: 1px;
			overflow: hidden;
			clip-path: inset(50%);
		}

		tbody tr {
			position: relative;
			display: grid;
			grid-template-columns: minmax(2.5rem, auto) 1fr auto;
			column-gap: 0.75rem;
			padding: 0.375rem 0 0.375rem 2.4375rem;
		}

		tbody :is(th, td) {
			padding: 0;
		}

		.summary {
			grid-area: 1 / 2;
			color: var(--color-muted);
		}

		.amount {
			grid-area: 1 / 3;
		}

		.time,
		.status {
			grid-row: 2;
			color: var(--color-muted);
			font-size: var(--size-label);
		}

		.status :global(svg) {
			position: absolute;
			top: 0.625rem;
			left: 0;
			width: 1.6875rem;
			height: 2.125rem;
		}
	}

	@media (min-width: 64rem) {
		.page {
			gap: 1.25rem;
		}

		.event {
			display: block;
		}

		.empty {
			min-height: min(35rem, 100dvh - 13rem);
			margin-top: 0;
		}

		.active {
			gap: 1rem;
		}

		.lines li {
			min-height: 3.25rem;
		}

		.lines :global(.image) {
			min-width: 2.75rem;
			min-height: 2.75rem;
		}

		h2 {
			margin-top: 0;
			font-size: 1.5rem;
		}

		table {
			width: 100%;
			border-collapse: collapse;
		}

		th,
		td {
			padding: 0.875rem 0.75rem;
			text-align: left;
			white-space: nowrap;
		}

		:is(th, td):first-child {
			padding-left: 0.25rem;
		}

		:is(th, td):last-child {
			padding-right: 0.25rem;
			text-align: right;
		}

		thead th {
			padding-block: 0.375rem;
			color: var(--color-muted);
			font-size: var(--size-label);
			font-weight: 700;
		}

		.summary {
			width: 40%;
			white-space: normal;
		}
	}
</style>
