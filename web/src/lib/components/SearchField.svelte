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
	<Icon name="search" size={22} />
	<span class="sr-only">{label}</span>
	<input {...rest} type="search" placeholder={label} bind:value />
</label>

<style>
	.search {
		display: flex;
		align-items: center;
		gap: 0.625rem;
		padding: 0 1rem 0 0.875rem;
		border: 2px solid var(--color-control);
		border-radius: var(--radius);
		background: var(--color-surface);
		color: var(--color-muted);
	}

	.search:has(input:focus-visible) {
		outline: 3px solid var(--color-focus);
		outline-offset: 2px;
	}

	input {
		flex: 1;
		min-width: 0;
		min-height: 3rem;
		border: 0;
		background: transparent;
		color: var(--color-text);
		font-size: var(--size-large);
		outline: none;
	}
</style>
