<script lang="ts">
	import type { Snippet } from 'svelte';
	import { euro } from '#lib/products.js';
	import { categoryLook, type MenuCategory, type MenuProduct } from '#lib/menu.js';
	import Badge from './Badge.svelte';
	import ProductImage from './ProductImage.svelte';

	let {
		menu,
		allow18,
		action
	}: { menu: MenuCategory[]; allow18: boolean; action: Snippet<[MenuProduct]> } = $props();

	let selected = $state<string>();
	const active = $derived(
		menu.some((category) => category.name === selected) ? selected : undefined
	);
	const shown = $derived(menu.filter((category) => !active || category.name === active));
</script>

{#if menu.length}
	<nav class="categories" aria-label="Categorieën">
		<button type="button" aria-pressed={!active} onclick={() => (selected = undefined)}>
			Alles
		</button>
		{#each menu as category (category.name)}
			<button
				type="button"
				aria-pressed={category.name === active}
				style:--tint={categoryLook(category.name).tint}
				onclick={() => (selected = category.name)}
			>
				{category.name}
			</button>
		{/each}
	</nav>
	{#each shown as category (category.name)}
		<section>
			<h2>{category.name}</h2>
			<ul>
				{#each category.products as product (product.id)}
					<li class="on-tint" style:background={categoryLook(category.name).tint}>
						<span class="picture">
							<ProductImage pictureId={product.pictureId} category={category.name} />
						</span>
						<div class="text">
							<h3>{product.name}</h3>
							{#if product.description}<p class="description muted">
									{product.description}
								</p>{/if}
							<p class="price">
								{euro(product.priceCents)}
								{#if product.is18Plus}<Badge>18+</Badge>{/if}
								{#if product.isSoldOut}<Badge tone="danger">Op</Badge>{/if}
							</p>
						</div>
						{#if product.is18Plus && !allow18}
							<span class="adults muted">Alleen 18+</span>
						{:else}
							{@render action(product)}
						{/if}
					</li>
				{/each}
			</ul>
		</section>
	{/each}
{:else}
	<p class="empty muted">Er staat nog niets op het menu</p>
{/if}

<style>
	.categories {
		position: sticky;
		top: 3.5rem;
		z-index: 1;
		display: flex;
		gap: 0.375rem;
		margin: 0 calc(-1 * var(--page-side));
		padding: 0.5rem var(--page-side);
		overflow-x: auto;
		background: var(--color-bg);
		scrollbar-width: none;
	}

	.categories button {
		flex: none;
		min-height: 2.75rem;
		padding: 0 0.875rem;
		border: 0;
		border-radius: var(--radius-pill);
		background: var(--tint, var(--color-secondary));
		font-size: var(--size-small);
		font-weight: 800;
		cursor: pointer;
	}

	.categories button[aria-pressed='true'] {
		background: var(--color-primary);
		color: var(--color-on-primary);
	}

	h2 {
		margin: 0.75rem 0 0.5rem;
		font-size: var(--size-h3);
		overflow-wrap: anywhere;
	}

	section + section h2 {
		margin-top: 1.25rem;
	}

	ul {
		display: grid;
		grid-template-columns: repeat(auto-fill, minmax(min(20.625rem, 100%), 1fr));
		gap: 0.625rem 0.75rem;
		margin: 0;
		padding: 0;
		list-style: none;
	}

	li {
		display: flex;
		align-items: center;
		gap: 0.875rem;
		padding-right: 0.75rem;
		overflow: hidden;
		border-radius: var(--radius-row);
	}

	li :global(button) {
		scroll-margin-block: 8rem 11rem;
	}

	li :global(.stepper span) {
		min-width: 1.375rem;
	}

	.picture {
		flex: none;
		align-self: stretch;
		width: 6.5rem;
		min-height: 7rem;
	}

	.text {
		flex: 1;
		min-width: 0;
		padding: 0.5rem 0;
		overflow-wrap: anywhere;
		hyphens: auto;
	}

	h3 {
		margin: 0;
		font-size: var(--size-large);
		font-weight: 800;
		line-height: 1.25;
	}

	.description {
		margin: 0.0625rem 0 0;
		font-size: var(--size-label);
		line-height: 1.3;
	}

	.price {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		gap: 0.25rem 0.375rem;
		margin: 0.25rem 0 0;
		font-size: var(--size-small);
		font-weight: 800;
	}

	.adults {
		flex: none;
		font-size: var(--size-label);
		font-weight: 800;
	}

	.empty {
		margin: 0;
		padding: 2.5rem 1.25rem;
		border-radius: var(--radius-panel);
		background: var(--color-panel);
		text-align: center;
	}

	@media (max-width: 24.25rem) {
		.picture {
			width: 4.5rem;
		}
	}

	@media (min-width: 64rem) {
		.categories {
			top: 4rem;
			flex-wrap: wrap;
			margin: 0;
			padding: 0.5rem 0;
		}
	}
</style>
