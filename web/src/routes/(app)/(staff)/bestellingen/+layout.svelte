<script lang="ts">
	import { onMount } from 'svelte';
	import { afterNavigate } from '$app/navigation';
	import { page } from '$app/state';
	import Alert from '#lib/components/Alert.svelte';
	import Badge from '#lib/components/Badge.svelte';
	import Button from '#lib/components/Button.svelte';
	import NoEvent from '#lib/components/NoEvent.svelte';
	import ProductImage from '#lib/components/ProductImage.svelte';
	import StatusGlass from '#lib/components/StatusGlass.svelte';
	import StatusLabel from '#lib/components/StatusLabel.svelte';
	import { glassLevels, statusLabels, type OrderStatus } from '#lib/orders.js';
	import { pollOrders } from '#lib/pollOrders.svelte.js';
	import type { LayoutProps } from './$types';
	import { setBoard } from './board.js';
	import OrderTime from './OrderTime.svelte';

	let { data, children }: LayoutProps = $props();

	let fresh = $state(new Set<number>());
	const poll = pollOrders(
		() => data,
		(next, previous) => {
			const known = new Set(previous?.map((order) => order.id));
			fresh = new Set(next?.filter((order) => !known.has(order.id)).map((order) => order.id));
		}
	);
	const orders = $derived(poll.orders);

	let now = $state(Date.now());
	// the server cannot know the device time zone, so the browser switches after hydration
	let timeZone = $state<string | undefined>('Europe/Amsterdam');
	onMount(() => {
		timeZone = undefined;
		const timer = setInterval(() => (now = Date.now()), 10_000);
		return () => clearInterval(timer);
	});
	const time = $derived(
		new Intl.DateTimeFormat('nl-NL', { hour: '2-digit', minute: '2-digit', timeZone })
	);
	setBoard({
		get orders() {
			return orders;
		},
		get now() {
			return now;
		},
		get time() {
			return time;
		},
		get search() {
			return search;
		}
	});
	const detail = $derived(page.params.id !== undefined);

	afterNavigate(({ from, to }) => {
		if (from?.route.id === '/(app)/(staff)/bestellingen/[id]' && !to?.params?.id)
			document.getElementById(`bestelling-${from.params?.id}`)?.focus();
	});

	const oldestFirst = (status: OrderStatus) =>
		(orders ?? []).filter((order) => order.status === status).sort((a, b) => a.id - b.id);
	let showAll = $state(false);
	const done = $derived(
		(orders ?? [])
			.filter((order) => order.status === 'Served' || order.status === 'Cancelled')
			.sort((a, b) => b.id - a.id)
	);
	const columns = $derived([
		{ key: 'nieuw', status: 'New', orders: oldestFirst('New') },
		{ key: 'bereiding', status: 'Preparing', orders: oldestFirst('Preparing') },
		{ key: 'geserveerd', status: 'Served', orders: done }
	] as const);
	const empty: Record<string, string> = {
		nieuw: 'Geen nieuwe bestellingen. Nieuwe bestellingen verschijnen hier vanzelf.',
		bereiding: 'Niets in bereiding.',
		geserveerd: 'Nog niets geserveerd.'
	};
	const tab = $derived(
		columns.find((column) => column.key === page.url.searchParams.get('kolom'))?.key ?? 'nieuw'
	);
	const search = $derived(tab === 'nieuw' ? '' : `?kolom=${tab}`);
	const placed = $derived(
		orders?.find((order) => String(order.id) === page.url.searchParams.get('geplaatst'))
	);
</script>

{#if orders === null}
	<NoEvent
		text={data.user.role === 'Admin'
			? 'Start een event om bestellingen te ontvangen.'
			: 'Zodra een event loopt, verschijnen de bestellingen hier.'}
		link={data.user.role === 'Admin' ? { href: '/events', label: 'Naar Events' } : null}
	/>
{:else}
	<div class="orders" class:detail>
		<header>
			<div>
				<h1>Bestellingen</h1>
				<p class="muted summary">
					{data.event?.name} ·
					{orders.length}
					{orders.length === 1 ? 'bestelling' : 'bestellingen'} · ververst automatisch
				</p>
			</div>
			<div class="behalf">
				<Button href="/bestellen" variant="amber" icon="plus">Bestellen namens gast</Button>
			</div>
		</header>

		{#if placed}
			<div class="notice">
				<Alert variant="ok">
					Bestelling #{placed.id} geplaatst voor {placed.guestName}
				</Alert>
			</div>
		{/if}

		{#if poll.failed}
			<div class="notice">
				<Alert variant="warn">Verversen lukt nu niet. We proberen het zo opnieuw.</Alert>
			</div>
		{/if}

		<nav class="tabs" aria-label="Kolommen">
			{#each columns as column (column.key)}
				<a
					href="?kolom={column.key}"
					style:--tint="var(--color-status-{column.status.toLowerCase()})"
					aria-current={tab === column.key ? 'page' : undefined}
					data-sveltekit-replacestate
					data-sveltekit-reset="false"
				>
					<StatusGlass level={glassLevels[column.status]} height={34} />
					<span>{statusLabels[column.status]} {column.orders.length}</span>
				</a>
			{/each}
		</nav>

		<div class="board">
			{#each columns as column (column.key)}
				{@const visible =
					column.key === 'geserveerd' && !showAll
						? column.orders.slice(0, 5)
						: column.orders}
				<section
					class="column on-tint"
					style:--tint="var(--color-status-{column.status.toLowerCase()})"
					class:current={tab === column.key}
					aria-labelledby="kolom-{column.key}"
				>
					<h2 id="kolom-{column.key}">
						<StatusGlass level={glassLevels[column.status]} />
						<span class="status">{statusLabels[column.status]}</span>
						{column.orders.length}
					</h2>
					{#if visible.length}
						<ul class="orders-list">
							{#each visible as order (order.id)}
								<li>
									<a
										id="bestelling-{order.id}"
										class="order"
										href="/bestellingen/{order.id}{search}"
										aria-current={String(order.id) === page.params.id
											? 'page'
											: undefined}
									>
										<div class="head">
											<h3>
												<span class="sr-only">Bestelling </span>#{order.id}
												<span class="name">{order.guestName}</span>
											</h3>
											<OrderTime {order} />
										</div>
										{#if order.status === 'Cancelled'}
											<StatusLabel status="Cancelled" />
										{/if}
										<ul class="lines">
											{#each order.lines as line, i (i)}
												<li>
													<ProductImage
														pictureId={line.pictureId}
														category={line.category}
														size={44}
													/>
													<span>
														<strong>
															{line.quantity}× {line.productName}
														</strong>
														{#if line.optionsText}
															<span class="options muted">
																{line.optionsText}
															</span>
														{/if}
													</span>
												</li>
											{/each}
										</ul>
										{#if fresh.has(order.id)}
											<p class="fresh">
												<Badge tone="ink">Nieuw binnen</Badge>
											</p>
										{/if}
									</a>
								</li>
							{/each}
						</ul>
						{#if visible.length < column.orders.length}
							<button type="button" class="more" onclick={() => (showAll = true)}>
								Toon alle {column.orders.length}
							</button>
						{/if}
						<p class="hint muted">Tik op een bestelling voor details en status.</p>
					{:else}
						<div class="empty">
							<StatusGlass level={glassLevels[column.status]} height={110} />
							<p>{empty[column.key]}</p>
						</div>
					{/if}
				</section>
			{/each}
		</div>
	</div>
	{#if detail}
		<a class="scrim" href="/bestellingen{search}" tabindex="-1" aria-hidden="true"></a>
	{/if}
{/if}

{#if !detail}
	{@render children()}
{:else if orders}
	<section class="panel">
		{@render children()}
	</section>
{/if}

<style>
	header {
		display: flex;
		align-items: center;
		justify-content: space-between;
		gap: 1rem;
		margin-bottom: 0.875rem;
	}

	h1 {
		margin: 0;
	}

	.summary {
		margin: 0.1875rem 0 0;
		font-size: var(--size-small);
	}

	.behalf,
	.scrim,
	.column,
	h2 {
		display: none;
	}

	.notice {
		margin-bottom: 0.75rem;
	}

	.tabs {
		display: flex;
		gap: 0.375rem;
	}

	.tabs a {
		display: flex;
		flex: 1;
		flex-direction: column;
		align-items: center;
		justify-content: center;
		gap: 0.3125rem;
		min-height: 5.25rem;
		border-radius: 1.5rem;
		background: var(--color-sunken);
		font-size: var(--size-label);
		font-weight: 700;
		text-decoration: none;
		white-space: nowrap;
	}

	.tabs a[aria-current='page'] {
		flex-grow: 1.25;
		border-radius: 1.5rem 1.5rem 0 0;
		background: var(--tint);
		font-weight: 900;
	}

	.board {
		display: grid;
		flex: 1;
	}

	.column {
		flex-direction: column;
		min-width: 0;
		padding: 0.75rem;
		border-radius: 1.5rem 1.5rem 0 0;
		background: var(--tint);
	}

	.column.current {
		display: flex;
	}

	ul {
		margin: 0;
		padding: 0;
		list-style: none;
	}

	.orders-list {
		display: grid;
		gap: 0.625rem;
	}

	.order {
		--badge-bg: var(--color-sunken);

		display: block;
		padding: 0.875rem 1rem;
		border-radius: var(--radius-row);
		background: var(--color-surface);
		text-decoration: none;
		overflow-wrap: anywhere;
	}

	.head {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		justify-content: space-between;
		gap: 0.25rem 0.5rem;
	}

	h3 {
		margin: 0;
		font-size: var(--size-h3);
	}

	.name {
		font-weight: 700;
	}

	.lines {
		margin-top: 0.5rem;
	}

	.lines li {
		display: flex;
		align-items: center;
		gap: 0.75rem;
		min-height: 3.25rem;
		line-height: 1.3;
	}

	strong {
		font-weight: 900;
	}

	.options {
		font-size: var(--size-label);
		font-weight: 700;
	}

	.fresh {
		margin: 0.5rem 0 0;
	}

	.more {
		width: 100%;
		min-height: 3rem;
		border: 0;
		border-radius: var(--radius);
		background: none;
		font-weight: 800;
		cursor: pointer;
	}

	.hint {
		margin: 1rem 0 0.25rem;
		font-size: var(--size-small);
		text-align: center;
	}

	.empty {
		display: flex;
		flex: 1;
		flex-direction: column;
		align-items: center;
		justify-content: center;
		gap: 1.125rem;
		padding: 1.75rem 1rem;
		font-size: 1.125rem;
		font-weight: 800;
		text-align: center;
	}

	.empty p {
		margin: 0;
	}

	@media (max-width: 63.999rem) {
		.orders:not(.detail) {
			display: flex;
			flex-direction: column;
			min-height: calc(100dvh - 3.625rem - var(--tabbar-height));
			margin-bottom: -1.25rem;
		}

		.notice,
		.tabs,
		.board {
			margin-inline: calc(0.75rem - var(--page-side));
		}

		.column:first-child {
			border-top-left-radius: 0;
		}

		.column:last-child {
			border-top-right-radius: 0;
		}

		.detail > :not(header),
		.detail .summary {
			display: none;
		}

		.summary,
		.detail > header {
			position: absolute;
			width: 1px;
			height: 1px;
			overflow: hidden;
			clip-path: inset(50%);
		}
	}

	@media (min-width: 64rem) {
		header {
			margin-bottom: 1.125rem;
		}

		.behalf {
			display: block;
		}

		.scrim {
			position: fixed;
			inset: 0;
			z-index: 2;
			display: block;
			background: var(--color-scrim);
		}

		.panel {
			position: fixed;
			inset: 0 0 0 auto;
			z-index: 2;
			width: 27.5rem;
			padding: 1.375rem;
			border-radius: 2.25rem 0 0 2.25rem;
			overflow-y: auto;
			background: var(--color-surface);
		}

		.tabs,
		.hint {
			display: none;
		}

		.board {
			grid-template-columns: repeat(3, minmax(0, 1fr));
			gap: 1rem;
		}

		.column,
		.column.current {
			display: flex;
			min-height: 38.125rem;
			padding: 1.125rem 0.875rem 0.875rem;
			border-radius: 2rem;
		}

		h2 {
			display: flex;
			align-items: center;
			gap: 0.75rem;
			margin: 0 0.375rem 0.875rem;
			font-size: 1.375rem;
		}

		.status {
			flex: 1;
		}
	}
</style>
