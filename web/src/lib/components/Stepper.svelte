<script lang="ts">
	import Icon from './Icon.svelte';

	let {
		label,
		value,
		min = false,
		max = false,
		onminus,
		onplus
	}: {
		label: string;
		value: number;
		min?: boolean;
		max?: boolean;
		onminus?: () => void;
		onplus: () => void;
	} = $props();
</script>

<div class="stepper" class:empty={value === 0}>
	{#if value > 0}
		{#if onminus}
			<button
				type="button"
				class="minus"
				aria-label="{label} minder"
				disabled={min}
				onclick={onminus}
			>
				<Icon name="minus" size={18} />
			</button>
		{/if}
		<span aria-label="{value} stuks">{value}</span>
	{/if}
	<button
		type="button"
		class="plus"
		aria-label={value && onminus ? `${label} meer` : `${label} toevoegen`}
		disabled={max}
		onclick={onplus}
	>
		<Icon name="plus" size={value ? 18 : 20} />
	</button>
</div>

<style>
	.stepper {
		display: flex;
		flex: none;
		align-items: center;
		height: 2.75rem;
		padding: 0.25rem;
		border: 1px solid var(--color-border);
		border-radius: 999px;
		background: var(--color-surface);
	}

	.empty {
		padding: 0;
		border: 0;
	}

	button {
		display: grid;
		place-items: center;
		width: 2.25rem;
		height: 2.25rem;
		border: 0;
		border-radius: 50%;
		cursor: pointer;
	}

	.minus {
		background: none;
	}

	.plus {
		background: var(--color-primary);
		color: var(--color-on-primary);
	}

	.empty .plus {
		width: 2.75rem;
		height: 2.75rem;
	}

	button:disabled {
		cursor: default;
		opacity: 0.35;
	}

	span {
		min-width: 2rem;
		font-weight: 600;
		text-align: center;
		font-variant-numeric: tabular-nums;
	}
</style>
