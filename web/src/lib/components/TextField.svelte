<script lang="ts">
	import type { HTMLInputAttributes, HTMLTextareaAttributes } from 'svelte/elements';
	import Icon from './Icon.svelte';

	let {
		label,
		error,
		type = 'text',
		multiline = false,
		value = $bindable(),
		...rest
	}: Omit<HTMLInputAttributes, 'value'> & {
		label: string;
		error?: string;
		multiline?: boolean;
		value?: string | number;
	} = $props();

	const id = $props.id();
	let visible = $state(false);
</script>

<div class="field">
	<label for={id}>{label}</label>
	<div class="control" class:invalid={error}>
		{#if multiline}
			<textarea
				{...rest as HTMLTextareaAttributes}
				{id}
				rows="3"
				bind:value
				aria-invalid={error ? 'true' : undefined}
				aria-describedby={error ? `${id}-error` : undefined}></textarea>
		{:else}
			<input
				{...rest}
				{id}
				bind:value
				type={type === 'password' && visible ? 'text' : type}
				aria-invalid={error ? 'true' : undefined}
				aria-describedby={error ? `${id}-error` : undefined}
			/>
		{/if}
		{#if type === 'password'}
			<button
				type="button"
				class="reveal"
				aria-label="Wachtwoord tonen"
				aria-pressed={visible}
				onclick={() => (visible = !visible)}
			>
				<Icon name="eye" size={20} />
			</button>
		{/if}
	</div>
	{#if error}
		<p class="error" id="{id}-error"><Icon name="alert" size={16} />{error}</p>
	{/if}
</div>

<style>
	.field {
		display: grid;
		gap: 0.375rem;
	}

	label {
		font-size: var(--size-label);
		font-weight: 600;
	}

	.control {
		display: flex;
		align-items: center;
		border: 1px solid var(--color-border);
		border-radius: var(--radius);
		background: var(--color-surface);
	}

	.control:focus-within {
		border-color: var(--color-text);
	}

	.control:has(input:read-only) {
		background: var(--color-sunken);
		color: var(--color-muted);
	}

	.control.invalid {
		border-color: var(--color-danger);
	}

	input,
	textarea {
		flex: 1;
		min-width: 0;
		width: 100%;
		min-height: 3rem;
		padding: 0 1rem;
		border: 0;
		border-radius: var(--radius);
		background: transparent;
		font-size: var(--size-body);
		outline: none;
	}

	textarea {
		padding: 0.75rem 1rem;
		resize: vertical;
	}

	.reveal {
		display: grid;
		place-items: center;
		width: 2.75rem;
		height: 2.75rem;
		border: 0;
		background: none;
		color: var(--color-muted);
		cursor: pointer;
	}

	.error {
		display: flex;
		align-items: center;
		gap: 0.375rem;
		margin: 0;
		color: var(--color-danger);
		font-size: var(--size-small);
	}

	.error :global(svg) {
		flex: none;
	}
</style>
