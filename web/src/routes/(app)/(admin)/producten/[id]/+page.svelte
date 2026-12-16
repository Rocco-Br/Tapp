<script lang="ts">
	import Alert from '#lib/components/Alert.svelte';
	import ConfirmDialog from '#lib/components/ConfirmDialog.svelte';
	import Panel from '#lib/components/Panel.svelte';
	import { priceInput } from '#lib/products.js';
	import ProductForm from '../ProductForm.svelte';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();

	const product = $derived(data.selected);
</script>

<svelte:head>
	<title>{product.name} · Producten · Tapp</title>
</svelte:head>

<Panel back="/producten" backLabel="Producten" title={product.name}>
	{#key product.id}
		<ProductForm
			action="?/save"
			values={form?.values ?? { ...product, price: priceInput(product.priceCents) }}
			categories={data.categories}
			stockItems={data.stockItems}
			saved={data.saved && !form}
			errors={form?.errors}
		/>
	{/key}

	<section class="delete">
		{#if form?.deleteError}
			<Alert>{form.deleteError}</Alert>
		{/if}
		<ConfirmDialog
			trigger="Product verwijderen"
			icon="trash"
			title="{product.name} verwijderen?"
			confirm="Verwijderen"
			action="?/delete"
		>
			Liever verbergen? Dan kun je hem later terugzetten.
		</ConfirmDialog>
	</section>
</Panel>

<style>
	.delete {
		display: grid;
		gap: 1rem;
	}
</style>
