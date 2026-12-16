<script lang="ts">
	import { enhance, type SubmitFunction } from '$app/forms';
	import { invalidateAll } from '$app/navigation';
	import { Cart, totalCents } from '#lib/cart.svelte.js';
	import Button from '#lib/components/Button.svelte';
	import CartBar from '#lib/components/CartBar.svelte';
	import CartPanel from '#lib/components/CartPanel.svelte';
	import MenuList from '#lib/components/MenuList.svelte';
	import NoEvent from '#lib/components/NoEvent.svelte';
	import OptionsDialog from '#lib/components/OptionsDialog.svelte';
	import Sheet from '#lib/components/Sheet.svelte';
	import Stepper from '#lib/components/Stepper.svelte';
	import type { MenuProduct } from '#lib/menu.js';
	import { euro } from '#lib/products.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();

	const cart = $derived(new Cart(data.user.username));
	$effect(() => cart.load());

	const lines = $derived(cart.priced(data.menu));
	const total = $derived(totalCents(lines));
	let cartOpen = $state(false);
	let chosen = $state<MenuProduct>();
	let sending = $state(false);
	let offline = $state(false);
	let error = $state<string>();

	const order: SubmitFunction<never, { error: string }> = () => {
		sending = true;
		offline = false;
		error = undefined;
		return async ({ result, update }) => {
			if (result.type === 'redirect') cart.clear();
			if (result.type === 'error') offline = true;
			else await update();
			if (result.type === 'failure') {
				error = result.data?.error;
				await invalidateAll();
			}
			sending = false;
		};
	};
</script>

<svelte:head>
	<title>Menu · Tapp</title>
</svelte:head>

{#snippet orderButton()}
	<form method="POST" action="?/order" use:enhance={order}>
		<input
			type="hidden"
			name="lines"
			value={JSON.stringify(
				lines.map(({ productId, optionIds, quantity }) => ({
					productId,
					optionIds,
					quantity
				}))
			)}
		/>
		<Button loading={sending} disabled={lines.some((line) => !line.product)}>
			Bestellen · {euro(total)}
		</Button>
		{#if offline}
			<p class="offline" role="alert">
				Geen verbinding. Je bestelling is niet verstuurd.
				<button>Opnieuw</button>
			</p>
		{:else}
			<p class="muted note">Je bestelling gaat direct naar de bar.</p>
		{/if}
	</form>
{/snippet}

{#if data.event}
	<div class="menu" class:filled={cart.count > 0}>
		<div>
			<h1>Menu</h1>
			<p class="muted">{data.event.name} · max. 10 stuks per keer</p>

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
			<CartPanel {cart} {lines} {error}>{@render orderButton()}</CartPanel>
		</aside>
	</div>

	<CartBar count={cart.count} totalCents={total} onclick={() => (cartOpen = true)} />

	{#if chosen}
		{@const product = chosen}
		<OptionsDialog
			{product}
			room={cart.room}
			onadd={(optionIds: number[], quantity: number) =>
				cart.add(product, optionIds, quantity)}
			onclose={() => (chosen = undefined)}
		/>
	{/if}

	<Sheet label="Winkelwagen" bind:open={cartOpen}>
		<CartPanel {cart} {lines} {error} onclose={() => (cartOpen = false)}>
			{@render orderButton()}
		</CartPanel>
	</Sheet>
{:else}
	<NoEvent />
{/if}

<style>
	h1 {
		margin-bottom: 0.25rem;
	}

	p {
		margin: 0 0 1rem;
		font-size: var(--size-small);
	}

	.note {
		margin: 0.75rem 0 0;
		font-size: var(--size-label);
		text-align: center;
	}

	.filled {
		padding-bottom: 5rem;
	}

	aside {
		display: none;
	}

	.offline {
		display: flex;
		align-items: center;
		justify-content: space-between;
		gap: 1rem;
		margin: 0.75rem 0 0;
		padding: 0.5rem 0.5rem 0.5rem 1rem;
		border-radius: var(--radius);
		background: var(--color-danger-bg);
		color: var(--color-danger);
		font-size: var(--size-small);
		font-weight: 600;
	}

	.offline button {
		min-height: 2.75rem;
		padding: 0 1rem;
		border: 1px solid var(--color-danger);
		border-radius: var(--radius);
		background: var(--color-surface);
		color: var(--color-danger);
		font-weight: 600;
		cursor: pointer;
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
