<script lang="ts">
	import Alert from '#lib/components/Alert.svelte';
	import Badge from '#lib/components/Badge.svelte';
	import ConfirmDialog from '#lib/components/ConfirmDialog.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import MutationLog from '#lib/components/MutationLog.svelte';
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

<a class="back" href="/voorraad"><Icon name="chevron-left" size={22} stroke={2.6} />Voorraad</a>

<div class="item">
	{#if data.saved && !form}
		<Alert variant="ok">Voorraaditem opgeslagen</Alert>
	{/if}

	<section class="stock on-tint">
		<div class="summary">
			<div class="name">
				<h2>{item.name}</h2>
				<p>Eenheid: {item.unit}</p>
				{#if label}<Badge tone="danger">{label}</Badge>{/if}
			</div>
			<strong>{item.quantity.toLocaleString('nl-NL')}</strong>
		</div>
		<div>
			<h3>Correctie</h3>
			{#key item.id}
				<StockCorrection
					values={form?.correction}
					done={form?.corrected}
					errors={form?.correctionErrors}
				/>
			{/key}
		</div>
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
</div>

<style>
	.back {
		display: inline-flex;
		align-items: center;
		gap: 0.25rem;
		min-height: 2.75rem;
		margin: 0 0 0.5rem -0.375rem;
		font-weight: 800;
		text-decoration: none;
	}

	.item {
		display: grid;
		gap: 1.5rem;
	}

	.stock {
		display: grid;
		gap: 1.125rem;
		padding: 1.25rem 1.375rem 1.375rem;
		border-radius: var(--radius-panel);
		background: var(--color-accent-bg);
	}

	.summary {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		gap: 0.5rem 1.125rem;
	}

	.name {
		flex: 1 1 7rem;
		min-width: 0;
		overflow-wrap: anywhere;
	}

	h2 {
		margin: 0;
		font-size: var(--size-h2);
		line-height: 1.15;
	}

	p {
		margin: 0.125rem 0 0.375rem;
		font-size: var(--size-small);
	}

	strong {
		font-size: 3.375rem;
		font-weight: 900;
		line-height: 1;
	}

	h3 {
		margin: 0 0 0.875rem;
		font-size: var(--size-h4);
	}

	.delete {
		display: grid;
		gap: 0.875rem;
	}

	@media (min-width: 64rem) {
		.back {
			display: none;
		}
	}
</style>
