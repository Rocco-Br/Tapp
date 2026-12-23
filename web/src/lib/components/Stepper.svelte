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

<div class="stepper">
	{#if value > 0}
		{#if onminus}
			<button
				type="button"
				class="minus"
				aria-label="{label} minder"
				disabled={min}
				onclick={onminus}
			>
				<Icon name="minus" size={22} stroke={2.8} />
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
		<Icon name="plus" size={22} stroke={2.8} />
	</button>
</div>

<style>
	.stepper {
		display: flex;
		flex: none;
		align-items: center;
	}

	button {
		display: grid;
		place-items: center;
		width: 2.75rem;
		height: 2.75rem;
		padding: 0;
		border: 0;
		border-radius: 50%;
		cursor: pointer;
	}

	.minus {
		background: var(--color-secondary);
	}

	.plus {
		background: var(--color-primary);
		color: var(--color-on-primary);
	}

	button:disabled {
		cursor: default;
		opacity: 0.35;
	}

	span {
		min-width: 1.5rem;
		font-size: 1.125rem;
		font-weight: 900;
		text-align: center;
		font-variant-numeric: tabular-nums;
	}
</style>
