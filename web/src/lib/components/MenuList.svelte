<script lang="ts">
	import type { Snippet } from 'svelte';
	import { euro } from '#lib/products.js';
	import { categoryIcon, type MenuCategory, type MenuProduct } from '#lib/menu.js';
	import Badge from './Badge.svelte';
	import Icon from './Icon.svelte';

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
					<li class="card">
						<span class="picture"><Icon name={categoryIcon(category.name)} /></span>
						<div class="text">
							<h3>{product.name}</h3>
							{#if product.description}<p class="description muted">
									{product.description}
								</p>{/if}
							<p class="price">
								{euro(product.priceCents)}
								{#if product.is18Plus}<Badge>18+</Badge>{/if}
								{#if product.isSoldOut}<Badge tone="warn">Op</Badge>{/if}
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
		gap: 0.5rem;
		margin: 0 -1rem;
		padding: 0.5rem 1rem 0.75rem;
		overflow-x: auto;
		border-bottom: 1px solid var(--color-border);
		background: var(--color-bg);
		scrollbar-width: none;
	}

	.categories button {
		flex: none;
		display: grid;
		place-items: center;
		min-height: 2.75rem;
		padding: 0 1.125rem;
		border: 1px solid var(--color-border);
		border-radius: 999px;
		background: none;
		color: inherit;
		font: inherit;
		font-size: var(--size-small);
		font-weight: 600;
		cursor: pointer;
	}

	.categories button[aria-pressed='true'] {
		border-color: var(--color-primary);
		background: var(--color-primary);
		color: var(--color-on-primary);
	}

	h2 {
		margin: 1.25rem 0 0.5rem;
		font-size: var(--size-h3);
	}

	ul {
		display: grid;
		gap: 0.5rem;
		margin: 0;
		padding: 0;
		list-style: none;
	}

	li {
		display: flex;
		align-items: center;
		gap: 1rem;
		padding: 0.75rem;
	}

	.picture {
		display: grid;
		flex: none;
		place-items: center;
		width: 3.5rem;
		height: 3.5rem;
		border-radius: 0.5rem;
		background: var(--color-sunken);
		color: var(--color-muted);
	}

	.text {
		flex: 1;
		min-width: 0;
	}

	h3 {
		margin: 0;
		font-size: var(--size-body);
		font-weight: 600;
	}

	.description {
		margin: 0;
		font-size: var(--size-label);
	}

	.price {
		display: flex;
		align-items: center;
		gap: 0.75rem;
		margin: 0.125rem 0 0;
		font-size: var(--size-small);
		font-weight: 600;
	}

	.adults {
		font-size: var(--size-label);
		white-space: nowrap;
	}

	.empty {
		padding: 2rem 1rem;
		text-align: center;
	}

	@media (min-width: 40rem) {
		ul {
			grid-template-columns: 1fr 1fr;
			gap: 1rem;
		}
	}

	@media (min-width: 64rem) {
		.categories {
			top: 4rem;
			margin: 0;
			padding: 0.75rem 0;
			border-bottom: 0;
		}
	}
</style>
