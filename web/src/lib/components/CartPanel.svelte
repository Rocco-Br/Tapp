<script lang="ts">
	import type { Snippet } from 'svelte';
	import { maxItems, totalCents, type Cart, type PricedLine } from '#lib/cart.svelte.js';
	import type { MenuCategory } from '#lib/menu.js';
	import { euro } from '#lib/products.js';
	import Alert from './Alert.svelte';
	import Icon from './Icon.svelte';
	import ProductImage from './ProductImage.svelte';
	import StatusGlass from './StatusGlass.svelte';
	import Stepper from './Stepper.svelte';

	let {
		menu,
		cart,
		lines,
		error,
		guest,
		onclose,
		children
	}: {
		menu: MenuCategory[];
		cart: Cart;
		lines: PricedLine[];
		error?: string;
		guest?: string;
		onclose?: () => void;
		children?: Snippet;
	} = $props();

	const categoryOf = (productId: number) =>
		menu.find(({ products }) => products.some(({ id }) => id === productId))?.name ?? null;
</script>

<section class="cart" aria-label="Winkelwagen">
	<header>
		<h2>Winkelwagen</h2>
		{#if onclose}
			<button type="button" class="close" aria-label="Sluiten" onclick={onclose}>
				<Icon name="x" size={22} stroke={2.8} />
			</button>
		{:else if cart.count}
			<span>{cart.count} {cart.count === 1 ? 'item' : 'items'}</span>
		{/if}
	</header>
	{#if guest}<p class="muted guest">Voor {guest}</p>{/if}
	{#if lines.length}
		<ul>
			{#each lines as line (`${line.productId}:${line.optionIds.join()}`)}
				<li class:gone={!line.product}>
					<ProductImage
						pictureId={line.product?.pictureId ?? null}
						category={categoryOf(line.productId)}
						size={62}
					/>
					{#if line.product}
						<div class="text">
							<p class="name">{line.name}</p>
							{#if line.optionsText}<p class="muted">{line.optionsText}</p>{/if}
							<p class="price">{euro(line.priceCents)}</p>
						</div>
						<Stepper
							label={line.name}
							value={line.quantity}
							max={cart.room === 0}
							onminus={() => cart.setQuantity(line, line.quantity - 1)}
							onplus={() => cart.setQuantity(line, line.quantity + 1)}
						/>
					{:else}
						<div class="text">
							<p class="name"><s>{line.name}</s></p>
							<p class="error">Niet meer beschikbaar</p>
						</div>
						<button type="button" class="remove" onclick={() => cart.remove(line)}>
							Verwijderen
						</button>
					{/if}
				</li>
			{/each}
		</ul>
		<div class="total">
			<span>Totaal</span>
			<strong>{euro(totalCents(lines))}</strong>
		</div>
		<p class="muted counter">{cart.count} van max. {maxItems} stuks</p>
		{#if error}
			<div class="alert"><Alert>{error}</Alert></div>
		{/if}
		{@render children?.()}
	{:else}
		<div class="empty">
			<StatusGlass level="empty" height={96} />
			<p>Je winkelwagen is leeg.</p>
		</div>
	{/if}
</section>

<style>
	header {
		display: flex;
		align-items: center;
		justify-content: space-between;
		gap: 0.75rem;
		margin-bottom: 0.25rem;
	}

	h2 {
		margin: 0;
		font-size: var(--size-h2);
		line-height: 1.15;
	}

	header span {
		font-size: var(--size-small);
		font-weight: 700;
		white-space: nowrap;
	}

	.close {
		display: grid;
		flex: none;
		place-items: center;
		width: 2.75rem;
		height: 2.75rem;
		padding: 0;
		border: 0;
		border-radius: 50%;
		background: var(--color-secondary);
		cursor: pointer;
	}

	ul {
		margin: 0;
		padding: 0;
		list-style: none;
	}

	li {
		display: flex;
		align-items: center;
		gap: 0.75rem;
		padding: 0.75rem 0;
		border-bottom: 2px solid var(--color-border);
	}

	li :global(.stepper) {
		gap: 0.5rem;
	}

	.gone > :global(.image) {
		filter: grayscale(1);
		opacity: 0.6;
	}

	.text {
		flex: 1;
		min-width: 0;
		overflow-wrap: anywhere;
		hyphens: auto;
	}

	p {
		margin: 0;
		font-size: var(--size-label);
	}

	.guest {
		overflow-wrap: anywhere;
	}

	.name {
		font-size: var(--size-large);
		font-weight: 800;
		line-height: 1.25;
	}

	.price {
		margin-top: 0.125rem;
		font-size: var(--size-small);
		font-weight: 700;
	}

	.error {
		color: var(--color-danger);
		font-weight: 700;
	}

	.remove {
		flex: none;
		min-height: 2.75rem;
		padding: 0 0.875rem;
		border: 0;
		border-radius: var(--radius-pill);
		background: var(--color-secondary);
		font-size: var(--size-small);
		font-weight: 800;
		cursor: pointer;
	}

	.total {
		display: flex;
		align-items: baseline;
		justify-content: space-between;
		gap: 0.75rem;
		margin-top: 1.125rem;
		font-size: 1.125rem;
		font-weight: 800;
	}

	.total strong {
		font-size: 1.5rem;
		font-weight: 900;
	}

	.counter {
		margin: 0.125rem 0 1rem;
	}

	.alert {
		margin-bottom: 0.75rem;
	}

	.empty {
		display: grid;
		justify-items: center;
		gap: 0.875rem;
		padding: 1.25rem 0;
	}

	.empty p {
		font-size: var(--size-large);
		font-weight: 800;
	}
</style>
