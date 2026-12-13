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
		column-gap: 1rem;
	}

	label {
		font-weight: 500;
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
		width: 2.75rem;
		height: 1.625rem;
		margin: 0;
		border-radius: 999px;
		background: var(--color-border);
		appearance: none;
		cursor: pointer;
		transition: background 0.15s;
	}

	input::before {
		content: '';
		position: absolute;
		top: 0.1875rem;
		left: 0.1875rem;
		width: 1.25rem;
		height: 1.25rem;
		border-radius: 50%;
		background: var(--color-surface);
		box-shadow: 0 1px 2px rgb(0 0 0 / 0.2);
		transition: translate 0.15s;
	}

	input:checked {
		background: var(--color-primary);
	}

	input:checked::before {
		translate: 1.125rem 0;
	}

	input:focus-visible {
		outline: 2px solid var(--color-text);
		outline-offset: 2px;
	}

	input:disabled {
		cursor: default;
		opacity: 0.6;
	}
</style>
