<script lang="ts">
	import { maxItems } from '#lib/cart.svelte.js';
	import type { MenuProduct } from '#lib/menu.js';
	import { euro } from '#lib/products.js';
	import Button from './Button.svelte';
	import Icon from './Icon.svelte';
	import Sheet from './Sheet.svelte';
	import Stepper from './Stepper.svelte';

	let {
		product,
		room,
		onadd,
		onclose
	}: {
		product: MenuProduct;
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
		<Icon name="glass" size={56} />
		<button type="button" class="close" aria-label="Sluiten" onclick={() => (open = false)}>
			<Icon name="x" />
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
				<legend>{group.name} <span>Kies 1</span></legend>
				<div class="tiles">
					{#each group.options as option, i (option.id)}
						<label>
							<input
								type="radio"
								name="group-{group.id}"
								value={option.id}
								checked={i === 0}
							/>
							<Icon name="tick" size={16} />
							{option.name}
						</label>
					{/each}
				</div>
			</fieldset>
		{/each}
		<div class="add">
			<Stepper
				label={product.name}
				value={quantity}
				max={quantity >= room}
				onminus={() => (quantity = Math.max(1, quantity - 1))}
				onplus={() => (quantity = Math.min(room, quantity + 1))}
			/>
			<Button>Toevoegen · {euro(product.priceCents * quantity)}</Button>
		</div>
		<p class="muted limit">Max. {maxItems} stuks per bestelling</p>
	</form>
</Sheet>

<style>
	.picture {
		position: relative;
		display: grid;
		place-items: center;
		height: 8.75rem;
		margin-bottom: 1rem;
		border-radius: var(--radius);
		background: var(--color-sunken);
		color: var(--color-muted);
	}

	.close {
		position: absolute;
		top: 0.5rem;
		right: 0.5rem;
		display: grid;
		place-items: center;
		width: 2.75rem;
		height: 2.75rem;
		border: 0;
		border-radius: 50%;
		background: var(--color-surface);
		color: var(--color-text);
		cursor: pointer;
	}

	.title {
		display: flex;
		align-items: baseline;
		justify-content: space-between;
		gap: 1rem;
		font-size: var(--size-h3);
		font-weight: 600;
	}

	h2 {
		margin: 0;
		font-size: var(--size-h2);
	}

	p {
		margin: 0.25rem 0 0;
		font-size: var(--size-small);
	}

	fieldset {
		margin: 1.25rem 0 0;
		padding: 0;
		border: 0;
	}

	legend {
		display: flex;
		justify-content: space-between;
		width: 100%;
		margin-bottom: 0.5rem;
		padding: 0;
		font-weight: 600;
	}

	legend span {
		padding: 0.125rem 0.5rem;
		border-radius: 999px;
		background: var(--color-neutral-bg);
		color: var(--color-neutral-text);
		font-size: var(--size-caption);
	}

	.tiles {
		display: grid;
		grid-template-columns: repeat(auto-fit, minmax(5.5rem, 1fr));
		gap: 0.5rem;
	}

	label {
		display: flex;
		align-items: center;
		justify-content: center;
		gap: 0.375rem;
		min-height: 3rem;
		padding: 0 0.5rem;
		border: 1px solid var(--color-border);
		border-radius: var(--radius);
		font-weight: 500;
		text-align: center;
		cursor: pointer;
	}

	label :global(svg) {
		display: none;
	}

	label:has(input:checked) {
		border: 2px solid var(--color-primary);
		background: var(--color-sunken);
		font-weight: 600;
	}

	label:has(input:checked) :global(svg) {
		display: block;
	}

	label:has(input:focus-visible) {
		outline: 2px solid var(--color-text);
		outline-offset: 2px;
	}

	input {
		position: absolute;
		opacity: 0;
	}

	.add {
		display: flex;
		gap: 1rem;
		margin-top: 1.25rem;
		padding-top: 1.25rem;
		border-top: 1px solid var(--color-border);
	}

	.add :global(.stepper) {
		height: 3rem;
	}

	.limit {
		margin-top: 1rem;
		font-size: var(--size-caption);
		text-align: center;
	}
</style>
