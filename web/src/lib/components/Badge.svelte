<script lang="ts">
	import type { Snippet } from 'svelte';

	let {
		tone = 'neutral',
		children
	}: { tone?: 'neutral' | 'new' | 'warn' | 'danger' | 'ink'; children: Snippet } = $props();
</script>

<span class="badge {tone}">{@render children()}</span>

<style>
	.badge {
		display: inline-block;
		padding: 0.0625rem 0.5625rem;
		border-radius: var(--radius-pill);
		font-size: var(--size-caption);
		font-weight: 800;
		line-height: 1.25rem;
		white-space: nowrap;
	}

	.neutral {
		background: var(--badge-bg, var(--color-sunken));
	}

	.new {
		background: var(--badge-bg, var(--color-status-new));
	}

	.warn {
		background: var(--badge-bg, var(--color-warn-bg));
		color: var(--color-warn-text);
	}

	.danger {
		background: var(--badge-bg, var(--color-danger-bg));
		color: var(--color-danger);
	}

	.ink {
		background: var(--color-primary);
		color: var(--color-on-primary);
	}
</style>
