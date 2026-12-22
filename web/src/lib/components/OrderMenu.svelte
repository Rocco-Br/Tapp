<script lang="ts">
	import type { Snippet } from 'svelte';
	import { enhance, type SubmitFunction } from '$app/forms';
	import { invalidateAll } from '$app/navigation';
	import { Cart, totalCents } from '#lib/cart.svelte.js';
	import Button from './Button.svelte';
	import CartBar from './CartBar.svelte';
	import CartPanel from './CartPanel.svelte';
	import MenuList from './MenuList.svelte';
	import OptionsDialog from './OptionsDialog.svelte';
	import Sheet from './Sheet.svelte';
	import Stepper from './Stepper.svelte';
	import { categoryIcon, type MenuCategory, type MenuProduct } from '#lib/menu.js';
	import { euro } from '#lib/products.js';

	let {
		menu,
		owner,
		allow18,
		guest,
		children
	}: {
		menu: MenuCategory[];
		owner: string;
		allow18: boolean;
		guest?: string;
		children: Snippet;
	} = $props();

	const cart = $derived(new Cart(owner));
	$effect(() => cart.load());

	const lines = $derived(cart.priced(menu));
	const total = $derived(totalCents(lines));
	let cartOpen = $state(false);
	let chosen = $state<MenuProduct>();
	let sending = $state(false);
	let offline = $state(false);
	let error = $state<string>();
	let sentKey = $state<string>();
	const cartUnchanged = $derived(cart.orderKey === sentKey);

	const order: SubmitFunction<never, { error: string }> = () => {
		sending = true;
		offline = false;
		error = undefined;
		sentKey = cart.orderKey;
		return async ({ result, update }) => {
			// an expired session also redirects, to the login page
			if (result.type === 'redirect' && result.location.includes('?geplaatst=')) cart.clear();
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
		<input type="hidden" name="key" value={cart.orderKey} />
		<Button loading={sending} disabled={lines.some((line) => !line.product)}>
			Bestellen · {euro(total)}
		</Button>
		{#if offline && cartUnchanged}
			<p class="offline" role="alert">
				Geen verbinding. De bestelling is misschien al binnen. Opnieuw proberen is veilig.
				<button>Opnieuw</button>
			</p>
		{:else if offline}
			<p class="offline" role="alert">
				Geen verbinding. De vorige bestelling is misschien al binnen. Kijk eerst bij de
				bestellingen.
			</p>
		{:else}
			<p class="muted note">
				{guest ? 'De' : 'Je'} bestelling gaat direct naar de bar.
			</p>
		{/if}
	</form>
{/snippet}

<div class="menu" class:filled={cart.count > 0} class:behalf={guest}>
	<div>
		{@render children()}
		<MenuList {menu} {allow18}>
			{#snippet action(product: MenuProduct)}
				{@const hasOptions = product.optionGroups.length > 0}
				{@const line = hasOptions ? undefined : cart.find(product.id)}
				<Stepper
					label={product.name}
					value={hasOptions ? cart.quantityOf(product.id) : (line?.quantity ?? 0)}
					max={cart.room === 0}
					onminus={line && (() => cart.setQuantity(line, line.quantity - 1))}
					onplus={() => (hasOptions ? (chosen = product) : cart.add(product))}
				/>
			{/snippet}
		</MenuList>
	</div>

	{#if !guest}
		<aside class="card">
			<CartPanel {cart} {lines} error={cartUnchanged ? error : undefined}>
				{@render orderButton()}
			</CartPanel>
		</aside>
	{/if}
</div>

<CartBar count={cart.count} totalCents={total} {guest} onclick={() => (cartOpen = true)} />

{#if chosen}
	{@const product = chosen}
	{@const category = menu.find(({ products }) => products.some(({ id }) => id === product.id))}
	<OptionsDialog
		{product}
		icon={categoryIcon(category?.name ?? '')}
		room={cart.room}
		onadd={(optionIds: number[], quantity: number) => cart.add(product, optionIds, quantity)}
		onclose={() => (chosen = undefined)}
	/>
{/if}

<Sheet label="Winkelwagen" bind:open={cartOpen}>
	<CartPanel
		{guest}
		{cart}
		{lines}
		error={cartUnchanged ? error : undefined}
		onclose={() => (cartOpen = false)}
	>
		{@render orderButton()}
	</CartPanel>
</Sheet>

<style>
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
			padding-bottom: 0;
		}

		.menu:not(.behalf) {
			display: grid;
			grid-template-columns: minmax(0, 1fr) 20rem;
			align-items: start;
			gap: 2rem;
		}

		aside {
			position: sticky;
			top: 6rem;
			display: block;
			padding: 1.5rem;
		}
	}
</style>
