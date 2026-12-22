<script lang="ts">
	import { onMount } from 'svelte';
	import { afterNavigate } from '$app/navigation';
	import { page } from '$app/state';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import NoEvent from '#lib/components/NoEvent.svelte';
	import StatusLabel from '#lib/components/StatusLabel.svelte';
	import {
		isOpen,
		itemsText,
		minutesWaiting,
		statusLabels,
		waitingText,
		type Order,
		type OrderStatus
	} from '#lib/orders.js';
	import { pollOrders } from '#lib/pollOrders.svelte.js';
	import type { LayoutProps } from './$types';
	import { setBoard } from './board.js';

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

	const late = (order: Order) => isOpen(order) && minutesWaiting(order, now) >= 10;
	const since = (order: Order) =>
		isOpen(order)
			? waitingText(minutesWaiting(order, now))
			: `om ${time.format(new Date(order.createdAt))}`;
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
					<span class="count">
						{orders.length}
						{orders.length === 1 ? 'bestelling' : 'bestellingen'} ·
					</span>
					ververst automatisch
				</p>
			</div>
			<div class="behalf">
				<Button href="/bestellen" variant="secondary" icon="plus">
					Bestellen namens gast
				</Button>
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
					aria-current={tab === column.key ? 'page' : undefined}
					data-sveltekit-replacestate
					data-sveltekit-reset="false"
				>
					{statusLabels[column.status]}
					<span class="tab-count">{column.orders.length}</span>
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
					class="column"
					class:current={tab === column.key}
					aria-labelledby="kolom-{column.key}"
				>
					<h2 id="kolom-{column.key}">
						<StatusLabel status={column.status} />
						<span class="muted">{column.orders.length}</span>
					</h2>
					{#if visible.length}
						<ul>
							{#each visible as order (order.id)}
								<li>
									<a
										id="bestelling-{order.id}"
										class="card order"
										href="/bestellingen/{order.id}{search}"
										aria-current={String(order.id) === page.params.id
											? 'page'
											: undefined}
									>
										<h3><span class="sr-only">Bestelling </span>#{order.id}</h3>
										<div class="who">
											<span class="name">
												<strong>{order.guestName}</strong>
												{#if order.status === 'Cancelled'}
													<StatusLabel status="Cancelled" />
												{/if}
											</span>
											<span class="items">{itemsText(order)}</span>
											<span class="since" class:late={late(order)}>
												<Icon name="clock" size={15} />
												<time datetime={order.createdAt}>
													{since(order)}
												</time>
											</span>
										</div>
										{#if fresh.has(order.id)}<span
												class="dot"
												title="Nieuw binnen"
											>
												<span class="sr-only">Nieuw binnen</span>
											</span>{/if}
										<Icon name="chevron-right" />
									</a>
								</li>
							{/each}
						</ul>
						{#if visible.length < column.orders.length}
							<button type="button" class="more" onclick={() => (showAll = true)}>
								Toon alle {column.orders.length}
							</button>
						{/if}
					{:else}
						<p class="empty muted">{empty[column.key]}</p>
					{/if}
				</section>
			{/each}
		</div>
		{#if columns.find((column) => column.key === tab)?.orders.length}
			<p class="hint muted">Tik op een bestelling voor details en status.</p>
		{/if}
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
	}

	.behalf {
		display: none;
	}

	h1 {
		margin-bottom: 0.25rem;
	}

	.summary {
		margin: 0;
		font-size: var(--size-small);
	}

	.count {
		display: none;
	}

	.notice {
		margin-top: 1rem;
	}

	.tabs {
		display: flex;
		justify-content: space-between;
		gap: 0.75rem;
		margin: 1.5rem 0 1rem;
		border-bottom: 1px solid var(--color-border);
		overflow-x: auto;
		scrollbar-width: none;
	}

	.tabs a {
		display: flex;
		align-items: center;
		gap: 0.375rem;
		min-height: 2.75rem;
		margin-bottom: -1px;
		border-bottom: 3px solid transparent;
		color: var(--color-muted);
		font-weight: 500;
		text-decoration: none;
		white-space: nowrap;
	}

	.tabs a[aria-current='page'] {
		border-color: var(--color-text);
		color: var(--color-text);
		font-weight: 600;
	}

	.tab-count {
		padding: 0 0.5rem;
		border-radius: 999px;
		background: var(--color-sunken);
		color: var(--color-muted);
		font-size: var(--size-caption);
		font-weight: 600;
	}

	.column {
		display: none;
	}

	.column.current {
		display: block;
	}

	.column h2 {
		display: none;
	}

	ul {
		display: grid;
		gap: 0.625rem;
		margin: 0;
		padding: 0;
		list-style: none;
	}

	.order {
		display: flex;
		align-items: center;
		gap: 1rem;
		min-height: 4.5rem;
		padding: 0.75rem 1rem;
		color: inherit;
		text-decoration: none;
	}

	.order > :global(svg) {
		flex: none;
		color: var(--color-muted);
	}

	.order[aria-current='page'] {
		border-color: var(--color-text);
	}

	h3 {
		flex: none;
		min-width: 3.5rem;
		margin: 0;
		font-size: var(--size-h3);
	}

	.who {
		display: grid;
		flex: 1;
		gap: 0.125rem;
		min-width: 0;
		overflow-wrap: anywhere;
	}

	.name {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		gap: 0.125rem 0.5rem;
	}

	.items {
		display: -webkit-box;
		overflow: hidden;
		-webkit-box-orient: vertical;
		-webkit-line-clamp: 2;
		line-clamp: 2;
		font-size: var(--size-small);
	}

	.since {
		display: flex;
		align-items: center;
		gap: 0.375rem;
		color: var(--color-muted);
		font-size: var(--size-small);
	}

	.late {
		color: var(--color-warn-text);
		font-weight: 600;
	}

	.dot {
		flex: none;
		width: 0.625rem;
		height: 0.625rem;
		border-radius: 50%;
		background: var(--color-ok);
	}

	.more {
		width: 100%;
		min-height: 2.75rem;
		margin-top: 0.5rem;
		border: 0;
		background: none;
		font-weight: 600;
		cursor: pointer;
	}

	.empty {
		max-width: 16rem;
		margin: 3rem auto;
		font-size: var(--size-small);
		text-align: center;
	}

	.hint {
		margin: 1.5rem 0 0;
		font-size: var(--size-small);
		text-align: center;
	}

	.scrim {
		display: none;
	}

	@media (max-width: 63.999rem) {
		.detail > :not(header),
		.detail .summary {
			display: none;
		}

		.detail h1 {
			position: absolute;
			width: 1px;
			height: 1px;
			overflow: hidden;
			clip-path: inset(50%);
		}
	}

	@media (min-width: 64rem) {
		.scrim {
			position: fixed;
			inset: 4rem 0 0;
			z-index: 2;
			display: block;
			background: rgb(0 0 0 / 0.25);
		}

		.panel {
			position: fixed;
			top: 4rem;
			right: 0;
			bottom: 0;
			z-index: 2;
			width: 27.5rem;
			padding: 1.5rem 2rem 2rem;
			overflow-y: auto;
			background: var(--color-surface);
		}

		.behalf {
			display: block;
		}

		.count {
			display: inline;
		}

		.tabs,
		.hint {
			display: none;
		}

		.board {
			display: grid;
			grid-template-columns: repeat(3, minmax(0, 1fr));
			gap: 1.5rem;
			margin-top: 2rem;
		}

		.column,
		.column.current {
			display: block;
			min-height: 30rem;
			padding: 1rem;
			border-radius: 1rem;
			background: var(--color-sunken);
		}

		.column h2 {
			display: flex;
			align-items: center;
			justify-content: space-between;
			margin: 0 0 0.75rem;
			padding: 0 0.25rem;
			font-size: var(--size-small);
		}
	}
</style>
