<script lang="ts">
	import type { Snippet } from 'svelte';
	import Icon from './Icon.svelte';

	let { children }: { children: Snippet } = $props();
</script>

<p class="alert" role="alert">
	<Icon name="alert" size={20} />
	<span>{@render children()}</span>
</p>

<style>
	.alert {
		display: flex;
		gap: 0.75rem;
		margin: 0;
		padding: 0.875rem 1rem;
		border-radius: var(--radius);
		background: var(--color-danger-bg);
		color: var(--color-danger);
		font-size: var(--size-small);
		font-weight: 600;
	}

	.alert :global(svg) {
		flex: none;
	}
</style>
