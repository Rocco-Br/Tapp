<script lang="ts">
	import type { Snippet } from 'svelte';
	import { enhance, type SubmitFunction } from '$app/forms';
	import { invalidateAll } from '$app/navigation';
	import { Cart, totalCents } from '#lib/cart.svelte.js';
	import Alert from './Alert.svelte';
	import Button from './Button.svelte';
	import CartBar from './CartBar.svelte';
	import CartPanel from './CartPanel.svelte';
	import MenuList from './MenuList.svelte';
	import OptionsDialog from './OptionsDialog.svelte';
	import Sheet from './Sheet.svelte';
	import Stepper from './Stepper.svelte';
	import type { MenuCategory, MenuProduct } from '#lib/menu.js';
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
		{#if offline && cartUnchanged}
			<Alert>
				Geen verbinding. De bestelling is misschien al binnen. Opnieuw proberen is veilig.
			</Alert>
		{:else if offline}
			<Alert>
				Geen verbinding. De vorige bestelling is misschien al binnen. Kijk eerst bij de
				bestellingen.
			</Alert>
		{/if}
		<Button variant="amber" loading={sending} disabled={lines.some((line) => !line.product)}>
			{offline && cartUnchanged ? 'Opnieuw' : `Bestellen · ${euro(total)}`}
		</Button>
		{#if !offline}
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
			<CartPanel {menu} {cart} {lines} error={cartUnchanged ? error : undefined}>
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
		category={category?.name ?? null}
		room={cart.room}
		onadd={(optionIds: number[], quantity: number) => cart.add(product, optionIds, quantity)}
		onclose={() => (chosen = undefined)}
	/>
{/if}

<Sheet label="Winkelwagen" bind:open={cartOpen}>
	<CartPanel
		{guest}
		{menu}
		{cart}
		{lines}
		error={cartUnchanged ? error : undefined}
		onclose={() => (cartOpen = false)}
	>
		{@render orderButton()}
	</CartPanel>
</Sheet>

<style>
	form {
		display: grid;
		gap: 0.75rem;
	}

	.note {
		margin: 0;
		font-size: var(--size-label);
		text-align: center;
	}

	.filled {
		padding-bottom: 5.5rem;
	}

	aside {
		display: none;
	}

	@media (min-width: 64rem) {
		.menu {
			padding-bottom: 0;
		}

		.menu:not(.behalf) {
			display: grid;
			grid-template-columns: minmax(0, 1fr) 21.25rem;
			align-items: start;
			gap: 2.25rem;
		}

		aside {
			position: sticky;
			top: 5.375rem;
			display: block;
			max-height: calc(100dvh - 6.375rem);
			margin-top: 0.5rem;
			padding: 1rem 1.125rem 1.375rem;
			overflow-y: auto;
		}
	}
</style>
