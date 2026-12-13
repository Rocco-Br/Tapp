<script lang="ts">
	let {
		legend,
		name,
		options,
		value,
		disabled = false
	}: {
		legend: string;
		name: string;
		options: { value: string; label: string }[];
		value: string;
		disabled?: boolean;
	} = $props();
</script>

<fieldset {disabled}>
	<legend>{legend}</legend>
	<div class="options">
		{#each options as option (option.value)}
			<label>
				<input type="radio" {name} value={option.value} checked={option.value === value} />
				<span>{option.label}</span>
			</label>
		{/each}
	</div>
</fieldset>

<style>
	fieldset {
		display: grid;
		gap: 0.375rem;
		min-width: 0;
		margin: 0;
		padding: 0;
		border: 0;
	}

	legend {
		margin-bottom: 0.375rem;
		padding: 0;
		font-size: var(--size-label);
		font-weight: 600;
	}

	.options {
		display: flex;
		padding: 0.25rem;
		border-radius: var(--radius);
		background: var(--color-sunken);
	}

	label {
		flex: 1;
	}

	input {
		position: absolute;
		opacity: 0;
	}

	span {
		display: grid;
		place-items: center;
		min-height: 2.75rem;
		border-radius: 0.5rem;
		color: var(--color-muted);
		font-size: var(--size-small);
		cursor: pointer;
	}

	input:checked + span {
		background: var(--color-surface);
		box-shadow: 0 1px 2px rgb(0 0 0 / 0.12);
		color: var(--color-text);
		font-weight: 600;
	}

	input:focus-visible + span {
		outline: 2px solid var(--color-text);
	}

	fieldset:disabled span {
		cursor: default;
	}
</style>
