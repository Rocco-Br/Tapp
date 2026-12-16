<script lang="ts">
	import type { Snippet } from 'svelte';
	import Icon from './Icon.svelte';

	let {
		variant = 'danger',
		children
	}: { variant?: 'danger' | 'warn' | 'ok'; children: Snippet } = $props();
</script>

<p class="alert {variant}" role={variant === 'danger' ? 'alert' : 'status'}>
	<Icon name={variant === 'ok' ? 'check' : 'alert'} size={20} />
	<span>{@render children()}</span>
</p>

<style>
	.alert {
		display: flex;
		gap: 0.75rem;
		margin: 0;
		padding: 0.875rem 1rem;
		border-radius: var(--radius);
		font-size: var(--size-small);
		font-weight: 600;
	}

	.danger {
		background: var(--color-danger-bg);
		color: var(--color-danger);
	}

	.warn {
		background: var(--color-warn-bg);
		color: var(--color-warn-text);
	}

	.ok {
		background: var(--color-sunken);
	}

	.ok :global(svg) {
		color: var(--color-ok);
	}

	.alert :global(svg) {
		flex: none;
	}
</style>
