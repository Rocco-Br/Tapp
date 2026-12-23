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
		min-width: 0;
		margin: 0;
		padding: 0;
		border: 0;
	}

	legend {
		margin-bottom: 0.375rem;
		padding: 0;
		font-size: var(--size-label);
		font-weight: 800;
	}

	.options {
		display: flex;
		gap: 0.375rem;
	}

	label {
		display: flex;
		flex: 1;
	}

	input {
		position: absolute;
		opacity: 0;
	}

	span {
		display: grid;
		flex: 1;
		place-items: center;
		min-height: 3.125rem;
		padding: 0.25rem 0.375rem;
		border-radius: var(--radius);
		background: var(--color-secondary);
		font-size: var(--size-small);
		font-weight: 800;
		line-height: 1.2;
		text-align: center;
		cursor: pointer;
	}

	input:checked + span {
		background: var(--color-primary);
		color: var(--color-on-primary);
	}

	input:focus-visible + span {
		outline: 3px solid var(--color-focus);
		outline-offset: 2px;
	}

	fieldset:disabled span {
		cursor: default;
		opacity: 0.6;
	}
</style>
