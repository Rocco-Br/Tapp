<script lang="ts">
	import Panel from '#lib/components/Panel.svelte';
	import ProductForm from '../ProductForm.svelte';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
</script>

<svelte:head>
	<title>Nieuw product · Tapp</title>
</svelte:head>

<Panel back="/producten" backLabel="Producten" title="Nieuw product">
	<ProductForm
		values={form?.values}
		categories={data.categories}
		stockItems={data.stockItems}
		errors={form?.errors}
	/>
</Panel>
