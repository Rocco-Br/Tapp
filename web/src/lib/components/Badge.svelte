<script lang="ts">
	import type { Snippet } from 'svelte';

	let {
		tone = 'neutral',
		children
	}: { tone?: 'neutral' | 'new' | 'warn' | 'danger'; children: Snippet } = $props();
</script>

<span class="badge {tone}">{@render children()}</span>

<style>
	.badge {
		display: inline-block;
		padding: 0.125rem 0.5rem;
		border-radius: 999px;
		font-size: var(--size-caption);
		font-weight: 600;
		white-space: nowrap;
	}

	.neutral {
		background: var(--color-neutral-bg);
		color: var(--color-neutral-text);
	}

	.new {
		background: var(--color-new-bg);
		color: var(--color-new-text);
	}

	.warn {
		background: var(--color-warn-bg);
		color: var(--color-warn-text);
	}

	.danger {
		background: var(--color-danger-bg);
		color: var(--color-danger);
	}
</style>
