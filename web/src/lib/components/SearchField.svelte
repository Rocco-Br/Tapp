<script lang="ts">
	import type { HTMLInputAttributes } from 'svelte/elements';
	import Icon from './Icon.svelte';

	let {
		label,
		value = $bindable(''),
		...rest
	}: Omit<HTMLInputAttributes, 'value'> & { label: string; value?: string } = $props();
</script>

<label class="search">
	<Icon name="search" size={20} />
	<span class="sr-only">{label}</span>
	<input {...rest} type="search" placeholder={label} bind:value />
</label>

<style>
	.search {
		display: flex;
		align-items: center;
		gap: 0.75rem;
		padding: 0 1rem;
		border: 1px solid var(--color-border);
		border-radius: var(--radius);
		background: var(--color-surface);
		color: var(--color-muted);
	}

	.search:focus-within {
		border-color: var(--color-text);
	}

	input {
		flex: 1;
		min-width: 0;
		min-height: 3rem;
		border: 0;
		background: transparent;
		color: var(--color-text);
		font-size: var(--size-body);
		outline: none;
	}
</style>
