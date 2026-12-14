<script lang="ts">
	import { page } from '$app/state';
	import Badge from '#lib/components/Badge.svelte';
	import Button from '#lib/components/Button.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import SearchField from '#lib/components/SearchField.svelte';
	import { stockLabel } from '#lib/stock.js';
	import type { LayoutProps } from './$types';

	let { data, children }: LayoutProps = $props();

	let query = $state(page.url.searchParams.get('q') ?? '');
	const items = $derived.by(() => {
		const q = query.trim().toLowerCase();
		return data.items.filter((item) => item.name.toLowerCase().includes(q));
	});
	const admin = $derived(data.user.role === 'Admin');
	const detail = $derived(page.url.pathname !== '/voorraad');
	const count = (label: string) => data.items.filter((item) => stockLabel(item) === label).length;
	const summary = $derived(
		[
			`${data.items.length} ${data.items.length === 1 ? 'voorraaditem' : 'voorraaditems'}`,
			count('Op') && `${count('Op')} op`,
			count('Bijna op') && `${count('Bijna op')} bijna op`
		]
			.filter(Boolean)
			.join(' · ')
	);
</script>

<div class="stock" class:admin class:detail>
	<header>
		<div>
			<h1>Voorraad</h1>
			<p class="muted">{summary}</p>
		</div>
		{#if admin}
			<div class="new">
				<Button href="/voorraad/nieuw" icon="plus">
					<span class="short">Nieuw</span><span class="long">Nieuw voorraaditem</span>
				</Button>
			</div>
		{/if}
	</header>

	<section class="list" aria-label="Voorraad">
		<form role="search">
			<SearchField label="Zoek voorraaditem" name="q" bind:value={query} />
		</form>
		<div class="card">
			{#if items.length}
				<div class="row head" aria-hidden="true">
					<span class="name">Naam</span>
					<span class="unit">Eenheid</span>
					<span class="quantity">Hoeveelheid</span>
				</div>
				<ul>
					{#each items as item (item.id)}
						{@const label = stockLabel(item)}
						{#snippet cells()}
							<span class="name">{item.name}</span>
							<span class="unit">{item.unit}</span>
							<span class="quantity">{item.quantity.toLocaleString('nl-NL')}</span>
							<span class="badge">
								{#if label}<Badge tone="danger">{label}</Badge>{/if}
							</span>
						{/snippet}
						<li class:low={label}>
							{#if admin}
								<a
									class="row"
									href="/voorraad/{item.id}"
									aria-current={String(item.id) === page.params.id
										? 'page'
										: undefined}
								>
									{@render cells()}
									<Icon name="chevron-right" />
								</a>
							{:else}
								<div class="row">{@render cells()}</div>
							{/if}
						</li>
					{/each}
				</ul>
			{:else}
				<p class="empty muted">
					{query.trim()
						? `Geen resultaten voor '${query.trim()}'`
						: 'Nog geen voorraaditems.'}
				</p>
			{/if}
		</div>
	</section>

	{#if admin}
		<section class="panel">
			{@render children()}
		</section>
	{:else}
		{@render children()}
	{/if}
</div>

<style>
	header {
		display: flex;
		align-items: flex-start;
		justify-content: space-between;
		gap: 1rem;
	}

	h1 {
		margin: 0;
	}

	header p {
		margin: 0 0 1.5rem;
	}

	.list {
		display: grid;
		gap: 1rem;
	}

	ul {
		margin: 0;
		padding: 0;
		list-style: none;
	}

	.row {
		display: grid;
		grid-template-columns: 1fr auto auto auto;
		grid-template-areas: 'name badge quantity chevron' 'unit badge quantity chevron';
		align-items: center;
		column-gap: 0.75rem;
		padding: 0.75rem 1rem;
		color: inherit;
		text-decoration: none;
	}

	li + li {
		border-top: 1px solid var(--color-border);
	}

	.head {
		display: none;
	}

	.name {
		grid-area: name;
		font-weight: 600;
		overflow-wrap: anywhere;
	}

	.unit {
		grid-area: unit;
		color: var(--color-muted);
		font-size: var(--size-small);
	}

	.quantity {
		grid-area: quantity;
		font-size: var(--size-h3);
		font-weight: 700;
		font-variant-numeric: tabular-nums;
		text-align: right;
	}

	.low .quantity {
		color: var(--color-danger);
	}

	.badge {
		grid-area: badge;
	}

	.row > :global(svg) {
		grid-area: chevron;
		color: var(--color-muted);
	}

	.row[aria-current='page'] {
		background: var(--color-accent-bg);
		box-shadow: inset 3px 0 var(--color-primary);
	}

	.new {
		position: fixed;
		right: 1rem;
		bottom: calc(var(--tabbar-height) + 1rem);
		z-index: 1;
	}

	.long {
		display: none;
	}

	.empty {
		margin: 0;
		padding: 2rem 1rem;
		text-align: center;
	}

	@media (max-width: 63.999rem) {
		.admin .list {
			padding-bottom: 4.5rem;
		}

		.stock:not(.detail) .panel,
		.detail header,
		.detail .list {
			display: none;
		}
	}

	@media (min-width: 64rem) {
		.admin {
			display: grid;
			grid-template-columns: minmax(0, 17fr) minmax(0, 11fr);
			align-items: start;
			gap: 0 2rem;
		}

		header {
			grid-column: 1 / -1;
		}

		.new {
			position: static;
		}

		.short {
			display: none;
		}

		.long {
			display: inline;
		}

		.row > :global(svg) {
			display: none;
		}

		.row {
			grid-template-columns: 7fr 5fr 3fr 3fr;
			grid-template-areas: 'name unit quantity badge';
			min-height: 3.25rem;
			padding: 0 1rem;
		}

		.head {
			display: grid;
			min-height: 2.75rem;
			border-bottom: 1px solid var(--color-border);
			color: var(--color-muted);
			font-size: var(--size-caption);
		}

		.head .name,
		.head .quantity {
			font-size: inherit;
			font-weight: 500;
		}

		.head .unit {
			color: inherit;
			font-size: inherit;
		}

		.unit {
			font-size: var(--size-body);
		}

		.quantity {
			font-size: var(--size-body);
			font-weight: 600;
		}

		.low .quantity {
			color: inherit;
		}

		.badge {
			justify-self: end;
		}
	}
</style>
