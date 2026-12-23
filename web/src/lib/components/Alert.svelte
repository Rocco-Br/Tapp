<script lang="ts">
	import type { Snippet } from 'svelte';
	import Icon from './Icon.svelte';

	let {
		variant = 'danger',
		children
	}: { variant?: 'danger' | 'warn' | 'ok'; children: Snippet } = $props();
</script>

<p class="alert {variant}" role={variant === 'danger' ? 'alert' : 'status'}>
	<Icon name={variant === 'ok' ? 'check' : 'alert'} size={22} />
	<span>{@render children()}</span>
</p>

<style>
	.alert {
		display: flex;
		align-items: center;
		gap: 0.625rem;
		margin: 0;
		padding: 0.75rem 0.875rem;
		border-radius: var(--radius);
		font-size: var(--size-small);
		font-weight: 800;
		line-height: 1.35;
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
		background: var(--color-ok-bg);
		color: var(--color-ok);
	}

	.alert :global(svg) {
		flex: none;
	}
</style>
