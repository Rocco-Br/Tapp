<script lang="ts">
	import { Cart } from '#lib/cart.svelte.js';
	import CartBar from '#lib/components/CartBar.svelte';
	import MenuList from '#lib/components/MenuList.svelte';
	import Stepper from '#lib/components/Stepper.svelte';
	import type { MenuProduct } from '#lib/menu.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();

	const cart = $derived(new Cart(data.user.username));
	$effect(() => cart.load());

	const lines = $derived(cart.priced(data.menu));
	const totalCents = $derived(lines.reduce((sum, line) => sum + line.priceCents, 0));
</script>

<svelte:head>
	<title>Menu · Tapp</title>
</svelte:head>

<div class="menu" class:filled={cart.count > 0}>
	<h1>Menu</h1>
	<p class="muted">max. 10 stuks per keer</p>

	<MenuList menu={data.menu} allow18={data.user.is18Plus}>
		{#snippet action(product: MenuProduct)}
			{@const line = product.optionGroups.length ? undefined : cart.find(product.id)}
			<Stepper
				label={product.name}
				value={line?.quantity ?? 0}
				max={cart.room === 0}
				onminus={() => line && cart.setQuantity(line, line.quantity - 1)}
				onplus={() => {
					if (!product.optionGroups.length) cart.add(product);
				}}
			/>
		{/snippet}
	</MenuList>
</div>

<CartBar count={cart.count} {totalCents} />

<style>
	h1 {
		margin-bottom: 0.25rem;
	}

	p {
		margin: 0 0 1rem;
		font-size: var(--size-small);
	}

	.filled {
		padding-bottom: 5rem;
	}
</style>
