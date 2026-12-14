<script lang="ts">
	import Icon from '#lib/components/Icon.svelte';
	import type { components } from '#lib/api/schema.js';
	import type { StockRow } from '#lib/products.js';

	let {
		legend,
		rows = $bindable(),
		stockItems,
		error
	}: {
		legend: string;
		rows: StockRow[];
		stockItems: components['schemas']['StockItemDto'][];
		error?: string;
	} = $props();

	const id = $props.id();
</script>

<fieldset aria-describedby={error ? `${id}-error` : undefined}>
	<legend>{legend}</legend>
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
				<Icon name="trash" size={20} />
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
		<Icon name="plus" size={18} />Voorraaditem
	</button>
</fieldset>

<style>
	fieldset {
		display: grid;
		gap: 0.5rem;
		min-width: 0;
		margin: 0;
		padding: 0;
		border: 0;
	}

	legend {
		margin-bottom: 0.375rem;
		padding: 0;
		font-size: var(--size-label);
		font-weight: 600;
	}

	.row {
		display: grid;
		grid-template-columns: minmax(0, 1fr) 7rem auto;
		align-items: center;
		gap: 0.5rem;
	}

	select,
	input {
		width: 100%;
		min-height: 3rem;
		padding: 0 0.75rem;
		border: 1px solid var(--color-border);
		border-radius: var(--radius);
		background: var(--color-surface);
		font-size: var(--size-body);
	}

	select:focus,
	input:focus {
		border-color: var(--color-text);
		outline: none;
	}

	.amount {
		display: flex;
		align-items: center;
		gap: 0.375rem;
	}

	input {
		min-width: 0;
		padding-right: 0.25rem;
	}

	.unit {
		min-width: 1.5rem;
		color: var(--color-muted);
		font-size: var(--size-small);
	}

	.icon,
	.add {
		display: inline-flex;
		align-items: center;
		justify-content: center;
		gap: 0.25rem;
		min-width: 2.75rem;
		min-height: 2.75rem;
		border: 0;
		background: none;
		cursor: pointer;
	}

	.icon {
		color: var(--color-muted);
	}

	.add {
		justify-self: start;
		padding: 0 0.25rem;
		font-size: var(--size-small);
		font-weight: 600;
	}

	.error {
		display: flex;
		align-items: center;
		gap: 0.375rem;
		margin: 0;
		color: var(--color-danger);
		font-size: var(--size-small);
	}
</style>
