<script lang="ts">
	import { maxItems } from '#lib/cart.svelte.js';
	import type { MenuProduct } from '#lib/menu.js';
	import { euro } from '#lib/products.js';
	import Badge from './Badge.svelte';
	import Button from './Button.svelte';
	import Icon from './Icon.svelte';
	import ProductImage from './ProductImage.svelte';
	import Sheet from './Sheet.svelte';
	import Stepper from './Stepper.svelte';

	let {
		product,
		category,
		room,
		onadd,
		onclose
	}: {
		product: MenuProduct;
		category: string | null;
		room: number;
		onadd: (optionIds: number[], quantity: number) => void;
		onclose: () => void;
	} = $props();

	let open = $state(true);
	let quantity = $state(1);

	$effect(() => {
		if (!open) onclose();
	});

	function onsubmit(event: SubmitEvent) {
		event.preventDefault();
		const form = new FormData(event.currentTarget as HTMLFormElement);
		onadd(
			product.optionGroups.map((group) => Number(form.get(`group-${group.id}`))),
			quantity
		);
		open = false;
	}
</script>

<Sheet label={product.name} bind:open>
	<div class="picture">
		<ProductImage pictureId={product.pictureId} {category} />
		<button type="button" class="close" aria-label="Sluiten" onclick={() => (open = false)}>
			<Icon name="x" size={22} stroke={2.8} />
		</button>
	</div>
	<div class="title">
		<h2>{product.name}</h2>
		<span>{euro(product.priceCents)}</span>
	</div>
	{#if product.description}<p class="muted">{product.description}</p>{/if}
	<form {onsubmit}>
		{#each product.optionGroups as group (group.id)}
			<fieldset>
				<legend>{group.name} <Badge>Kies 1</Badge></legend>
				<div class="tiles">
					{#each group.options as option, i (option.id)}
						<label>
							<input
								type="radio"
								name="group-{group.id}"
								value={option.id}
								checked={i === 0}
							/>
							{option.name}
							{#if option.isSoldOut}<Badge tone="danger">Op</Badge>{/if}
						</label>
					{/each}
				</div>
			</fieldset>
		{/each}
		<div class="add">
			<Stepper
				label={product.name}
				value={quantity}
				min={quantity <= 1}
				max={quantity >= room}
				onminus={() => quantity--}
				onplus={() => quantity++}
			/>
			<Button>Toevoegen · {euro(product.priceCents * quantity)}</Button>
		</div>
		<p class="muted limit">Max. {maxItems} stuks per bestelling</p>
	</form>
</Sheet>

<style>
	.picture {
		position: relative;
		height: 16.875rem;
		margin: -1.25rem -1.25rem 1.25rem;
	}

	.close {
		position: absolute;
		top: 1rem;
		right: 1rem;
		display: grid;
		place-items: center;
		width: 2.75rem;
		height: 2.75rem;
		padding: 0;
		border: 0;
		border-radius: 50%;
		background: var(--color-surface);
		cursor: pointer;
	}

	.title {
		display: flex;
		align-items: baseline;
		justify-content: space-between;
		gap: 1rem;
		font-size: 1.125rem;
		font-weight: 900;
	}

	h2 {
		min-width: 0;
		margin: 0;
		font-size: var(--size-h2);
		line-height: 1.15;
		overflow-wrap: anywhere;
		hyphens: auto;
	}

	.title span {
		white-space: nowrap;
	}

	p {
		margin: 0.1875rem 0 0;
		font-size: var(--size-small);
		overflow-wrap: anywhere;
	}

	fieldset {
		min-width: 0;
		margin: 1.125rem 0 0;
		padding: 0;
		border: 0;
	}

	legend {
		display: flex;
		align-items: center;
		gap: 0.5rem;
		margin-bottom: 0.5rem;
		padding: 0;
		font-weight: 800;
	}

	.tiles {
		display: grid;
		grid-template-columns: repeat(auto-fit, minmax(5.5rem, 1fr));
		gap: 0.5rem;
	}

	label {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		justify-content: center;
		gap: 0 0.375rem;
		min-width: 0;
		min-height: 3.125rem;
		padding: 0.25rem 0.5rem;
		border-radius: var(--radius);
		background: var(--color-secondary);
		font-weight: 800;
		line-height: 1.2;
		text-align: center;
		overflow-wrap: anywhere;
		hyphens: auto;
		cursor: pointer;
	}

	label:has(input:checked) {
		background: var(--color-primary);
		color: var(--color-on-primary);
	}

	label:has(input:focus-visible) {
		outline: 3px solid var(--color-focus);
		outline-offset: 2px;
	}

	input {
		position: absolute;
		opacity: 0;
	}

	.add {
		display: flex;
		align-items: center;
		gap: 0.875rem;
		margin-top: 1.125rem;
	}

	.add :global(.stepper span) {
		min-width: 2.125rem;
	}

	.limit {
		margin-top: 0.75rem;
		font-size: var(--size-label);
		text-align: center;
	}
</style>
