<script lang="ts">
	import { page } from '$app/state';
	import Badge from '#lib/components/Badge.svelte';
	import Button from '#lib/components/Button.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import ProductImage from '#lib/components/ProductImage.svelte';
	import SearchField from '#lib/components/SearchField.svelte';
	import { categoryLook } from '#lib/menu.js';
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
		{#if groups.length}
			<div class="groups">
				{#each groups as [category, products] (category)}
					{@const tint = categoryLook(category).tint}
					<div>
						<h2 style:background={tint}>{category}</h2>
						<ul>
							{#each products as product (product.id)}
								{@const current = String(product.id) === page.params.id}
								<li>
									<a
										class="row"
										class:on-tint={current}
										style:background={current ? tint : undefined}
										href="/producten/{product.id}"
										aria-current={current ? 'page' : undefined}
									>
										<ProductImage
											pictureId={product.pictureId}
											{category}
											size={52}
										/>
										<span>
											<span class="name" class:muted={product.isHidden}>
												{product.name}
											</span>
											<span class="price muted">
												{euro(product.priceCents)}
											</span>
										</span>
										<span class="badges">
											{#if product.isHidden}<Badge>Verborgen</Badge>{/if}
											{#if product.is18Plus}<Badge>18+</Badge>{/if}
										</span>
										<Icon name="chevron-right" size={20} />
									</a>
								</li>
							{/each}
						</ul>
					</div>
				{/each}
			</div>
		{:else}
			<p class="empty muted">
				{query.trim() ? `Geen resultaten voor '${query.trim()}'` : 'Nog geen producten.'}
			</p>
		{/if}
	</section>

	<section class="panel">
		{@render children()}
	</section>
</div>

<style>
	header {
		display: flex;
		align-items: center;
		justify-content: space-between;
		gap: 0.75rem;
		margin-bottom: 0.875rem;
	}

	h1 {
		margin: 0;
	}

	header p {
		margin: 0.1875rem 0 0;
		font-size: var(--size-small);
	}

	.new {
		flex: none;
	}

	.new :global(.button) {
		min-height: 3.125rem;
		padding: 0.25rem 1.125rem 0.25rem 0.875rem;
		font-size: var(--size-body);
	}

	.long {
		display: none;
	}

	.list {
		display: grid;
		gap: 0.875rem;
	}

	ul {
		display: grid;
		gap: 0.125rem;
		margin: 0;
		padding: 0;
		list-style: none;
	}

	.groups {
		display: grid;
		gap: 1.125rem;
	}

	h2 {
		width: fit-content;
		margin: 0.25rem 0 0.375rem;
		padding: 0.1875rem 0.875rem;
		border-radius: 0.9375rem;
		font-size: var(--size-body);
		line-height: 1.5rem;
		overflow-wrap: anywhere;
	}

	.row {
		display: grid;
		grid-template-columns: auto minmax(5rem, 1fr) auto auto;
		align-items: center;
		gap: 0.875rem;
		min-height: 4.25rem;
		padding: 0.5rem 0.75rem 0.5rem 0.5rem;
		border-radius: var(--radius-row);
		text-decoration: none;
	}

	.name,
	.price {
		display: block;
	}

	.name {
		font-size: var(--size-large);
		font-weight: 800;
		overflow-wrap: anywhere;
	}

	.price {
		font-size: var(--size-small);
	}

	.badges {
		display: flex;
		flex-wrap: wrap;
		justify-content: flex-end;
		gap: 0.25rem 0.5rem;
	}

	.empty {
		margin: 0;
		padding: 2rem 1rem;
		text-align: center;
	}

	@media (max-width: 63.999rem) {
		.products:not(.detail) .panel,
		.detail header,
		.detail .list {
			display: none;
		}
	}

	@media (min-width: 64rem) {
		.products {
			display: grid;
			grid-template-columns: repeat(2, minmax(0, 1fr));
			align-items: start;
			gap: 0 2rem;
		}

		header {
			grid-column: 1 / -1;
			margin-bottom: 1.125rem;
		}

		.new :global(.button) {
			padding: 0.25rem 1.25rem;
		}

		.short {
			display: none;
		}

		.long {
			display: inline;
		}
	}
</style>
