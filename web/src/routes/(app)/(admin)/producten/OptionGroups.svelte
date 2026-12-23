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
	<div>
		<h3 id="{id}-title">Optiegroepen</h3>
		<p class="muted hint">De gast kiest één optie per groep.</p>
	</div>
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
					<Icon name="trash" size={22} stroke={2.8} />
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
							<Icon name="trash" size={22} stroke={2.8} />
						</button>
					</div>
					<StockUsage
						legend="Voorraadverbruik {option.name || `optie ${o + 1}`}"
						bind:rows={option.stockAmounts}
						{stockItems}
						nested
					/>
				</div>
			{/each}
			<button
				type="button"
				class="add"
				aria-label="Optie toevoegen"
				onclick={() => group.options.push(newOption())}
			>
				<Icon name="plus" size={20} stroke={2.8} />Optie
			</button>
		</fieldset>
	{/each}
	<button
		type="button"
		class="add"
		aria-label="Groep toevoegen"
		onclick={() => groups.push({ id: null, name: '', options: [newOption()] })}
	>
		<Icon name="plus" size={20} stroke={2.8} />Groep
	</button>
</section>

<style>
	section {
		display: grid;
		gap: 0.875rem;
	}

	h3 {
		margin: 0;
		font-size: var(--size-h4);
	}

	.hint {
		margin: -1rem 0 0;
		font-size: var(--size-label);
	}

	.group {
		display: grid;
		gap: 0.875rem;
		min-width: 0;
		margin: 0;
		padding: 1rem;
		border: 0;
		border-radius: 1.5rem;
		background: var(--color-panel);
	}

	.option {
		display: grid;
		gap: 0.5rem;
		padding-top: 0.75rem;
		border-top: 2px solid color-mix(in srgb, var(--color-text) 8%, var(--color-panel));
	}

	.line {
		display: grid;
		grid-template-columns: minmax(0, 1fr) auto;
		align-items: end;
		gap: 0.375rem;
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
		width: 3.25rem;
		height: 3.25rem;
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
