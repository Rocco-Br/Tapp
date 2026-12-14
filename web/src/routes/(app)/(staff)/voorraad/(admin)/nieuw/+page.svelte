<script lang="ts">
	import Panel from '../Panel.svelte';
	import StockItemForm from '../StockItemForm.svelte';
	import type { PageProps } from './$types';

	let { form }: PageProps = $props();
</script>

<svelte:head>
	<title>Nieuw voorraaditem · Tapp</title>
</svelte:head>

<Panel title="Nieuw voorraaditem">
	<StockItemForm values={form?.values} errors={form?.errors} />
</Panel>
