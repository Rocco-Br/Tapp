<script lang="ts">
	import Alert from '#lib/components/Alert.svelte';
	import Badge from '#lib/components/Badge.svelte';
	import ConfirmDialog from '#lib/components/ConfirmDialog.svelte';
	import MutationLog from '#lib/components/MutationLog.svelte';
	import Panel from '#lib/components/Panel.svelte';
	import StockCorrection from '../StockCorrection.svelte';
	import StockItemForm from '../StockItemForm.svelte';
	import { stockLabel } from '#lib/stock.js';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();

	const item = $derived(data.selected);
	const label = $derived(stockLabel(item));
</script>

<svelte:head>
	<title>{item.name} · Voorraad · Tapp</title>
</svelte:head>

<Panel back="/voorraad" backLabel="Voorraad" title={item.name}>
	<div class="summary">
		<p class="muted">Eenheid: {item.unit}</p>
		<p class="quantity" class:low={label}>
			<strong>{item.quantity.toLocaleString('nl-NL')}</strong>
			{#if label}<Badge tone="danger">{label}</Badge>{/if}
		</p>
	</div>

	{#if data.saved && !form}
		<Alert variant="ok">Voorraaditem opgeslagen</Alert>
	{/if}

	<section>
		<h3>Correctie</h3>
		{#key item.id}
			<StockCorrection
				values={form?.correction}
				done={form?.corrected}
				errors={form?.correctionErrors}
			/>
		{/key}
	</section>

	<section>
		<h3>Mutatielog</h3>
		<MutationLog entries={data.log} />
	</section>

	<section>
		<h3>Wijzigen</h3>
		{#key item.id}
			<StockItemForm action="?/save" values={form?.values ?? item} errors={form?.errors} />
		{/key}
	</section>

	<section class="delete">
		{#if form?.deleteError}
			<Alert>{form.deleteError}</Alert>
		{/if}
		<ConfirmDialog
			trigger="Voorraaditem verwijderen"
			icon="trash"
			title="{item.name} verwijderen?"
			confirm="Verwijderen"
			action="?/delete"
		>
			{item.name} verdwijnt uit de voorraad. Dit kun je niet ongedaan maken.
		</ConfirmDialog>
	</section>
</Panel>

<style>
	.summary {
		margin-top: -1.25rem;
	}

	p {
		margin: 0;
	}

	.quantity {
		display: flex;
		align-items: center;
		gap: 0.75rem;
		margin-top: 0.75rem;
	}

	strong {
		font-size: 2.5rem;
		line-height: 1;
	}

	.delete {
		display: grid;
		gap: 1rem;
	}

	.low strong {
		color: var(--color-danger);
	}
</style>
