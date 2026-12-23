<script lang="ts">
	import Icon from '#lib/components/Icon.svelte';
	import type { components } from '#lib/api/schema.js';
	import type { StockRow } from '#lib/products.js';

	let {
		legend,
		rows = $bindable(),
		stockItems,
		nested = false,
		error
	}: {
		legend: string;
		rows: StockRow[];
		stockItems: components['schemas']['StockItemDto'][];
		nested?: boolean;
		error?: string;
	} = $props();

	const id = $props.id();
</script>

<fieldset aria-describedby={error ? `${id}-error` : undefined}>
	<legend class:sr-only={nested}>{legend}</legend>
	{#each rows as row, i (row)}
		<div class="row">
			<label class="sr-only" for="{id}-{i}">{legend}: voorraaditem {i + 1}</label>
			<select id="{id}-{i}" bind:value={row.stockItemId}>
				<option value={0} disabled>Kies voorraaditem</option>
				{#each stockItems as item (item.id)}
					<option value={item.id}>{item.name}</option>
				{/each}
			</select>
			<label class="amount">
				<span class="sr-only">{legend}: hoeveelheid {i + 1}</span>
				<input type="number" inputmode="numeric" min="1" bind:value={row.amount} />
				<span class="unit">
					{stockItems.find((item) => item.id === row.stockItemId)?.unit}
				</span>
			</label>
			<button
				type="button"
				class="icon"
				aria-label="{legend}: voorraaditem {i + 1} verwijderen"
				onclick={() => rows.splice(i, 1)}
			>
				<Icon name="trash" size={22} stroke={2.8} />
			</button>
		</div>
	{/each}
	{#if error}
		<p class="error" id="{id}-error"><Icon name="alert" size={16} />{error}</p>
	{/if}
	<button
		type="button"
		class="add"
		aria-label="Voorraaditem toevoegen"
		onclick={() => rows.push({ stockItemId: 0, amount: 1 })}
	>
		<Icon name="plus" size={20} stroke={2.8} />Voorraaditem
	</button>
</fieldset>

<style>
	fieldset {
		display: grid;
		gap: 0.625rem;
		min-width: 0;
		margin: 0;
		padding: 0;
		border: 0;
	}

	legend {
		margin-bottom: 0.625rem;
		padding: 0;
		font-size: var(--size-h4);
		font-weight: 900;
	}

	.row {
		display: grid;
		grid-template-columns: minmax(0, 1fr) auto auto;
		align-items: center;
		gap: 0.5rem;
	}

	select,
	input {
		width: 100%;
		min-height: 3rem;
		padding: 0 0.625rem;
		border: 2px solid var(--color-control);
		border-radius: var(--radius);
		background: var(--color-surface);
		font-size: var(--size-large);
	}

	.amount {
		display: flex;
		align-items: center;
		gap: 0.5rem;
	}

	input {
		width: 3.625rem;
		padding: 0 0.25rem;
		appearance: textfield;
		text-align: center;
	}

	.unit {
		min-width: 2.125rem;
		max-width: 5rem;
		font-size: var(--size-small);
		overflow-wrap: anywhere;
	}

	.icon,
	.add {
		display: inline-flex;
		align-items: center;
		justify-content: center;
		min-width: 2.75rem;
		min-height: 2.75rem;
		border: 0;
		border-radius: var(--radius-pill);
		cursor: pointer;
	}

	.icon {
		padding: 0;
		background: none;
		color: var(--color-danger);
	}

	.add {
		gap: 0.375rem;
		justify-self: start;
		padding: 0 1rem 0 0.625rem;
		background: var(--color-secondary);
		font-size: var(--size-small);
		font-weight: 800;
	}

	.error {
		display: flex;
		align-items: center;
		gap: 0.375rem;
		margin: 0;
		color: var(--color-error);
		font-size: var(--size-label);
		font-weight: 700;
	}

	.error :global(svg) {
		flex: none;
	}
</style>
