<script lang="ts">
	import type { HTMLInputAttributes } from 'svelte/elements';

	let {
		label,
		description,
		...rest
	}: HTMLInputAttributes & { label: string; description?: string } = $props();

	const id = $props.id();
</script>

<div class="switch">
	<label for={id}>{label}</label>
	{#if description}<p id="{id}-description">{description}</p>{/if}
	<input
		{...rest}
		{id}
		type="checkbox"
		role="switch"
		aria-describedby={description ? `${id}-description` : undefined}
	/>
</div>

<style>
	.switch {
		display: grid;
		grid-template-columns: 1fr auto;
		align-items: center;
		column-gap: 0.875rem;
	}

	label {
		font-size: var(--size-large);
		font-weight: 800;
	}

	label:has(+ input) {
		grid-row: 1 / span 2;
	}

	p {
		grid-row: 2;
		margin: 0;
		color: var(--color-muted);
		font-size: var(--size-label);
	}

	input {
		grid-row: 1 / span 2;
		grid-column: 2;
		position: relative;
		width: 3.75rem;
		height: 2.75rem;
		margin: 0;
		border: 0 solid transparent;
		border-width: 0.3125rem 0;
		border-radius: 1.0625rem / 1.375rem;
		background: var(--color-control) padding-box;
		appearance: none;
		cursor: pointer;
		transition: background-color 0.15s;
	}

	input::before {
		content: '';
		position: absolute;
		top: 0.25rem;
		left: 0.25rem;
		width: 1.625rem;
		height: 1.625rem;
		border-radius: 50%;
		background: var(--color-surface);
		transition: translate 0.15s;
	}

	input:checked {
		background-color: var(--color-primary);
	}

	input:checked::before {
		translate: 1.625rem 0;
	}

	input:disabled {
		cursor: default;
		opacity: 0.6;
	}
</style>
