<script lang="ts">
	import { page } from '$app/state';
	import Badge from '#lib/components/Badge.svelte';
	import SearchField from '#lib/components/SearchField.svelte';
	import type { LayoutProps } from './$types';

	let { data, children }: LayoutProps = $props();

	let query = $state(page.url.searchParams.get('q') ?? '');
	const items = $derived.by(() => {
		const q = query.trim().toLowerCase();
		return data.items.filter((item) => item.name.toLowerCase().includes(q));
	});
	const lowCount = $derived(data.items.filter((item) => item.quantity <= item.lowAt).length);
</script>

<div class="stock">
	<header>
		<h1>Voorraad</h1>
		<p class="muted">
			{data.items.length}
			{data.items.length === 1 ? 'voorraaditem' : 'voorraaditems'}{lowCount
				? ` · ${lowCount} bijna op`
				: ''}
		</p>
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
						{@const low = item.quantity <= item.lowAt}
						<li class="row" class:low>
							<span class="name">{item.name}</span>
							<span class="unit">{item.unit}</span>
							<span class="quantity">{item.quantity.toLocaleString('nl-NL')}</span>
							<span class="badge">
								{#if low}<Badge tone="danger">Bijna op</Badge>{/if}
							</span>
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

	{@render children()}
</div>

<style>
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
		grid-template-columns: 1fr auto auto;
		grid-template-areas: 'name badge quantity' 'unit badge quantity';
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

	.empty {
		margin: 0;
		padding: 2rem 1rem;
		text-align: center;
	}

	@media (min-width: 64rem) {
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
