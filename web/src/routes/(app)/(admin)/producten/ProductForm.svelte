<script lang="ts">
	import { enhance } from '$app/forms';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import Switch from '#lib/components/Switch.svelte';
	import TextField from '#lib/components/TextField.svelte';
	import { focusResult } from '#lib/focusResult.js';
	import type { components } from '#lib/api/schema.js';
	import type { GroupRow, StockRow } from '#lib/products.js';
	import OptionGroups from './OptionGroups.svelte';
	import PhotoField from './PhotoField.svelte';
	import StockUsage from './StockUsage.svelte';

	type Values = {
		name: string;
		description: string;
		category: string;
		price: string;
		is18Plus: boolean;
		isHidden: boolean;
		stockAmounts: StockRow[];
		optionGroups: GroupRow[];
	};

	let {
		action,
		values,
		categories,
		stockItems,
		pictureId = null,
		pictureError,
		saved = false,
		errors
	}: {
		action?: string;
		values?: Values;
		categories: string[];
		stockItems: components['schemas']['StockItemDto'][];
		pictureId?: string | null;
		pictureError?: string;
		saved?: boolean;
		errors?: Partial<
			Record<
				'name' | 'description' | 'category' | 'price' | 'stock' | 'groups' | 'form',
				string
			>
		>;
	} = $props();

	const id = $props.id();
	const initial = () => structuredClone({ stockAmounts: [], optionGroups: [], ...values });
	let { stockAmounts, optionGroups } = $state(initial());
	let category = $derived(values?.category ?? '');
	let submitting = $state(false);
	let shrinking = $state(false);
</script>

<form
	method="POST"
	{action}
	enctype="multipart/form-data"
	novalidate
	use:enhance={() => {
		submitting = true;
		return async ({ formElement, result, update }) => {
			await update({ reset: false });
			submitting = false;
			await focusResult(formElement, result);
		};
	}}
>
	{#if errors?.form}
		<Alert>{errors.form}</Alert>
	{:else if saved}
		<Alert variant="ok">Product opgeslagen</Alert>
	{/if}
	<PhotoField {pictureId} {category} error={pictureError} bind:busy={shrinking} />
	<TextField
		label="Naam"
		name="name"
		autocomplete="off"
		required
		maxlength={100}
		value={values?.name ?? ''}
		error={errors?.name}
	/>
	<TextField
		label="Beschrijving"
		name="description"
		multiline
		maxlength={500}
		value={values?.description ?? ''}
		error={errors?.description}
	/>
	<div class="pair">
		<TextField
			label="Categorie"
			name="category"
			autocomplete="off"
			list="{id}-categories"
			required
			maxlength={50}
			bind:value={category}
			error={errors?.category}
		/>
		<TextField
			label="Prijs (€)"
			name="price"
			inputmode="decimal"
			autocomplete="off"
			placeholder="0,00"
			required
			value={values?.price ?? ''}
			error={errors?.price}
		/>
	</div>
	<datalist id="{id}-categories">
		{#each categories as category (category)}
			<option value={category}></option>
		{/each}
	</datalist>
	<div class="switches">
		<Switch label="Alleen 18+" name="is18Plus" checked={values?.is18Plus ?? false} />
		<Switch label="Verborgen op het menu" name="isHidden" checked={values?.isHidden ?? false} />
	</div>
	<StockUsage
		legend="Voorraadverbruik"
		bind:rows={stockAmounts}
		{stockItems}
		error={errors?.stock}
	/>
	<input type="hidden" name="stockAmounts" value={JSON.stringify(stockAmounts)} />
	<OptionGroups bind:groups={optionGroups} {stockItems} error={errors?.groups} />
	<input type="hidden" name="optionGroups" value={JSON.stringify(optionGroups)} />
	<Button loading={submitting || shrinking}>
		{submitting ? 'Bezig met opslaan…' : 'Opslaan'}
	</Button>
</form>

<style>
	form {
		display: grid;
		gap: 1rem;
	}

	.pair {
		display: grid;
		grid-template-columns: minmax(0, 1.4fr) minmax(0, 1fr);
		align-items: start;
		gap: 0.75rem;
	}

	.switches {
		display: grid;
		gap: 0.25rem;
	}
</style>
