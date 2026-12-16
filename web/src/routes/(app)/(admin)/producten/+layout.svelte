<script lang="ts">
	import { page } from '$app/state';
	import Badge from '#lib/components/Badge.svelte';
	import Button from '#lib/components/Button.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import SearchField from '#lib/components/SearchField.svelte';
	import { euro } from '#lib/products.js';
	import type { LayoutProps } from './$types';

	let { data, children }: LayoutProps = $props();

	let query = $state(page.url.searchParams.get('q') ?? '');
	const groups = $derived.by(() => {
		const q = query.trim().toLowerCase();
		const matches = data.products.filter((product) => product.name.toLowerCase().includes(q));
		return Object.entries(Object.groupBy(matches, (product) => product.category));
	});
	const detail = $derived(page.url.pathname !== '/producten');
	const hidden = $derived(data.products.filter((product) => product.isHidden).length);
	const summary = $derived(
		[
			`${data.products.length} ${data.products.length === 1 ? 'product' : 'producten'}`,
			hidden && `${hidden} verborgen`
		]
			.filter(Boolean)
			.join(' · ')
	);
</script>

<div class="products" class:detail>
	<header>
		<div>
			<h1>Producten</h1>
			<p class="muted">{summary}</p>
		</div>
		<div class="new">
			<Button href="/producten/nieuw" icon="plus">
				<span class="short">Nieuw</span><span class="long">Nieuw product</span>
			</Button>
		</div>
	</header>

	<section class="list" aria-label="Producten">
		<form role="search">
			<SearchField label="Zoek product" name="q" bind:value={query} />
		</form>
		<div class="card">
			{#if groups.length}
				<div class="row head" aria-hidden="true">
					<span class="name">Naam</span>
					<span class="price">Prijs</span>
					<span class="age">18+</span>
					<span class="menu">Menu</span>
				</div>
				{#each groups as [category, products] (category)}
					<h2>{category}</h2>
					<ul>
						{#each products as product (product.id)}
							<li class:hidden={product.isHidden}>
								<a
									class="row"
									href="/producten/{product.id}"
									aria-current={String(product.id) === page.params.id
										? 'page'
										: undefined}
								>
									<span class="name">{product.name}</span>
									<span class="price">{euro(product.priceCents)}</span>
									<span class="age">
										{#if product.is18Plus}<Badge>18+</Badge>{/if}
									</span>
									<span class="menu">
										{#if product.isHidden}
											<Badge>Verborgen</Badge>
										{:else}
											<span class="visible">Zichtbaar</span>
										{/if}
									</span>
									<Icon name="chevron-right" />
								</a>
							</li>
						{/each}
					</ul>
				{/each}
			{:else}
				<p class="empty muted">
					{query.trim()
						? `Geen resultaten voor '${query.trim()}'`
						: 'Nog geen producten.'}
				</p>
			{/if}
		</div>
	</section>

	<section class="panel">
		{@render children()}
	</section>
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

	h2 {
		margin: 0;
		padding: 0.75rem 1rem 0.5rem;
		border-top: 1px solid var(--color-border);
		color: var(--color-muted);
		font-size: var(--size-label);
		font-weight: 700;
	}

	h2:first-of-type {
		border-top: 0;
	}

	ul {
		margin: 0;
		padding: 0;
		list-style: none;
	}

	.row {
		display: grid;
		grid-template-columns: 1fr auto auto auto;
		grid-template-areas: 'name age menu chevron' 'price age menu chevron';
		align-items: center;
		column-gap: 0.5rem;
		padding: 0.75rem 1rem;
		color: inherit;
		text-decoration: none;
	}

	li {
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

	.price {
		grid-area: price;
		color: var(--color-muted);
		font-size: var(--size-small);
		font-variant-numeric: tabular-nums;
	}

	.age {
		grid-area: age;
	}

	.menu {
		grid-area: menu;
	}

	.visible {
		display: none;
	}

	.hidden .name {
		color: var(--color-muted);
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
		.list {
			padding-bottom: 4.5rem;
		}

		.products:not(.detail) .panel,
		.detail header,
		.detail .list {
			display: none;
		}
	}

	@media (min-width: 64rem) {
		.products {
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

		.row {
			grid-template-columns: 7fr 3fr 2fr 3fr;
			grid-template-areas: 'name price age menu';
			column-gap: 1rem;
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

		.head .name {
			font-weight: 500;
		}

		.price {
			color: inherit;
			font-size: var(--size-body);
			text-align: right;
		}

		.head .price {
			color: inherit;
			font-size: inherit;
		}

		.visible {
			display: inline;
			color: var(--color-muted);
		}

		.hidden .price {
			color: var(--color-muted);
		}

		.row > :global(svg) {
			display: none;
		}
	}
</style>
