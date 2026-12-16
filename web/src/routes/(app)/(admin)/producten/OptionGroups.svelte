<script lang="ts">
	import Icon from '#lib/components/Icon.svelte';
	import TextField from '#lib/components/TextField.svelte';
	import type { components } from '#lib/api/schema.js';
	import type { GroupRow } from '#lib/products.js';
	import StockUsage from './StockUsage.svelte';

	let {
		groups = $bindable(),
		stockItems,
		error
	}: {
		groups: GroupRow[];
		stockItems: components['schemas']['StockItemDto'][];
		error?: string;
	} = $props();

	const id = $props.id();
	const newOption = () => ({ id: null, name: '', stockAmounts: [] });
</script>

<section aria-labelledby="{id}-title" aria-describedby={error ? `${id}-error` : undefined}>
	<div class="head">
		<h3 id="{id}-title">Optiegroepen</h3>
		<button
			type="button"
			class="add"
			aria-label="Groep toevoegen"
			onclick={() => groups.push({ id: null, name: '', options: [newOption()] })}
		>
			<Icon name="plus" size={18} />Groep
		</button>
	</div>
	<p class="muted hint">De gast kiest één optie per groep.</p>
	{#if error}
		<p class="error" id="{id}-error"><Icon name="alert" size={16} />{error}</p>
	{/if}
	{#each groups as group, g (group)}
		<fieldset class="group">
			<legend class="sr-only">Optiegroep {g + 1}</legend>
			<div class="line">
				<TextField
					label="Groep"
					placeholder="Smaak"
					autocomplete="off"
					maxlength={50}
					bind:value={group.name}
				/>
				<button
					type="button"
					class="icon"
					aria-label="Optiegroep {group.name || g + 1} verwijderen"
					onclick={() => groups.splice(g, 1)}
				>
					<Icon name="trash" size={20} />
				</button>
			</div>
			{#each group.options as option, o (option)}
				<div class="option">
					<div class="line">
						<TextField
							label="Optie {o + 1}"
							placeholder="Cola"
							autocomplete="off"
							maxlength={50}
							bind:value={option.name}
						/>
						<button
							type="button"
							class="icon"
							aria-label="Optie {option.name || o + 1} verwijderen"
							onclick={() => group.options.splice(o, 1)}
						>
							<Icon name="trash" size={20} />
						</button>
					</div>
					<StockUsage
						legend="Voorraadverbruik {option.name || `optie ${o + 1}`}"
						bind:rows={option.stockAmounts}
						{stockItems}
					/>
				</div>
			{/each}
			<button
				type="button"
				class="add"
				aria-label="Optie toevoegen"
				onclick={() => group.options.push(newOption())}
			>
				<Icon name="plus" size={18} />Optie
			</button>
		</fieldset>
	{/each}
</section>

<style>
	section {
		display: grid;
		gap: 0.75rem;
	}

	.head {
		display: flex;
		align-items: center;
		justify-content: space-between;
	}

	h3 {
		margin: 0;
		font-size: var(--size-body);
	}

	.hint {
		margin: -0.75rem 0 0;
		font-size: var(--size-small);
	}

	.group {
		display: grid;
		gap: 1rem;
		min-width: 0;
		margin: 0;
		padding: 1rem;
		border: 0;
		border-radius: var(--radius);
		background: var(--color-sunken);
	}

	.option {
		display: grid;
		gap: 0.5rem;
		padding-top: 1rem;
		border-top: 1px solid var(--color-border);
	}

	.line {
		display: grid;
		grid-template-columns: minmax(0, 1fr) auto;
		align-items: end;
		gap: 0.5rem;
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
