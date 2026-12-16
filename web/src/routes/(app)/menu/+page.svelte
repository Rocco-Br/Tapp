<script lang="ts">
	import { Cart, totalCents } from '#lib/cart.svelte.js';
	import CartBar from '#lib/components/CartBar.svelte';
	import CartPanel from '#lib/components/CartPanel.svelte';
	import MenuList from '#lib/components/MenuList.svelte';
	import OptionsDialog from '#lib/components/OptionsDialog.svelte';
	import Sheet from '#lib/components/Sheet.svelte';
	import Stepper from '#lib/components/Stepper.svelte';
	import type { MenuProduct } from '#lib/menu.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();

	const cart = $derived(new Cart(data.user.username));
	$effect(() => cart.load());

	const lines = $derived(cart.priced(data.menu));
	let cartOpen = $state(false);
	let chosen = $state<MenuProduct>();
</script>

<svelte:head>
	<title>Menu · Tapp</title>
</svelte:head>

<div class="menu" class:filled={cart.count > 0}>
	<div>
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
					onplus={() =>
						product.optionGroups.length ? (chosen = product) : cart.add(product)}
				/>
			{/snippet}
		</MenuList>
	</div>

	<aside class="card">
		<CartPanel {cart} {lines} />
	</aside>
</div>

<CartBar count={cart.count} totalCents={totalCents(lines)} onclick={() => (cartOpen = true)} />

{#if chosen}
	{@const product = chosen}
	<OptionsDialog
		{product}
		room={cart.room}
		onadd={(optionIds: number[], quantity: number) => cart.add(product, optionIds, quantity)}
		onclose={() => (chosen = undefined)}
	/>
{/if}

<Sheet label="Winkelwagen" bind:open={cartOpen}>
	<CartPanel {cart} {lines} onclose={() => (cartOpen = false)} />
</Sheet>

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

	aside {
		display: none;
	}

	@media (min-width: 64rem) {
		.menu {
			display: grid;
			grid-template-columns: minmax(0, 1fr) 20rem;
			align-items: start;
			gap: 2rem;
			padding-bottom: 0;
		}

		aside {
			position: sticky;
			top: 6rem;
			display: block;
			padding: 1.5rem;
		}
	}
</style>
