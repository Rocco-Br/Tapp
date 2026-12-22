<script lang="ts">
	import type { Snippet } from 'svelte';
	import { maxItems, totalCents, type Cart, type PricedLine } from '#lib/cart.svelte.js';
	import { euro } from '#lib/products.js';
	import Alert from './Alert.svelte';
	import Icon from './Icon.svelte';
	import Stepper from './Stepper.svelte';

	let {
		cart,
		lines,
		error,
		guest,
		onclose,
		children
	}: {
		cart: Cart;
		lines: PricedLine[];
		error?: string;
		guest?: string;
		onclose?: () => void;
		children?: Snippet;
	} = $props();
</script>

<section class="cart" aria-label="Winkelwagen">
	<header>
		<h2>Winkelwagen</h2>
		{#if onclose}
			<button type="button" class="close" aria-label="Sluiten" onclick={onclose}>
				<Icon name="x" />
			</button>
		{:else if cart.count}
			<span class="muted">{cart.count} {cart.count === 1 ? 'item' : 'items'}</span>
		{/if}
	</header>
	{#if guest}<p class="muted guest">Voor {guest}</p>{/if}
	{#if error && lines.length}
		<Alert>{error}</Alert>
	{/if}
	{#if lines.length}
		<ul>
			{#each lines as line (`${line.productId}:${line.optionIds.join()}`)}
				<li>
					{#if line.product}
						<div>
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
						<div class="gone">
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
		{@render children?.()}
	{:else}
		<p class="muted">Je winkelwagen is leeg.</p>
	{/if}
</section>

<style>
	header {
		display: flex;
		align-items: center;
		justify-content: space-between;
		margin-bottom: 0.5rem;
	}

	h2 {
		margin: 0;
		font-size: var(--size-h3);
	}

	header span {
		font-size: var(--size-label);
	}

	.close {
		display: grid;
		place-items: center;
		width: 2.75rem;
		height: 2.75rem;
		margin: -0.5rem -0.5rem -0.5rem 0;
		border: 0;
		background: none;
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
		justify-content: space-between;
		gap: 1rem;
		padding: 0.875rem 0;
		border-bottom: 1px solid var(--color-border);
	}

	p {
		margin: 0;
		font-size: var(--size-label);
	}

	.guest {
		margin-bottom: 0.5rem;
		overflow-wrap: anywhere;
	}

	.name {
		font-size: var(--size-body);
		font-weight: 600;
	}

	.price {
		font-size: var(--size-small);
		font-weight: 600;
	}

	.gone {
		flex: 1;
	}

	.gone .name {
		color: var(--color-muted);
	}

	.error,
	.remove {
		color: var(--color-danger);
		font-weight: 600;
	}

	.remove {
		min-height: 2.75rem;
		padding: 0;
		border: 0;
		background: none;
		font-size: var(--size-label);
		cursor: pointer;
	}

	.total {
		display: flex;
		align-items: center;
		justify-content: space-between;
		margin-top: 1rem;
	}

	.total strong {
		font-size: var(--size-h3);
	}

	.counter {
		margin-bottom: 1rem;
	}
</style>
