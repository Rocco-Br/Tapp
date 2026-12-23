<script lang="ts">
	import type { Snippet } from 'svelte';
	import type { HTMLButtonAttributes, MouseEventHandler } from 'svelte/elements';
	import Icon from './Icon.svelte';
	import type { IconName } from './icons';

	let {
		variant = 'primary',
		icon,
		loading = false,
		href,
		children,
		...rest
	}: HTMLButtonAttributes & {
		variant?: 'primary' | 'amber' | 'secondary' | 'danger';
		icon?: IconName;
		loading?: boolean;
		href?: string;
		children: Snippet;
	} = $props();

	const onclick: MouseEventHandler<HTMLButtonElement> = (event) => {
		if (loading) event.preventDefault();
		else rest.onclick?.(event);
	};
</script>

{#snippet content()}
	{#if icon}<Icon name={icon} size={22} />{/if}
	{@render children()}
{/snippet}

{#if href}
	<a {href} class="button {variant}">{@render content()}</a>
{:else}
	<button
		{...rest}
		class="button {variant}"
		aria-disabled={loading || undefined}
		aria-busy={loading}
		{onclick}
	>
		{@render content()}
	</button>
{/if}

<style>
	.button {
		display: flex;
		align-items: center;
		justify-content: center;
		gap: 0.5rem;
		width: 100%;
		min-height: 3.375rem;
		padding: 0.25rem 1.25rem;
		border: 0;
		border-radius: var(--radius-button);
		font-size: var(--size-large);
		font-weight: 800;
		line-height: 1.2;
		text-align: center;
		text-decoration: none;
		cursor: pointer;
	}

	.button :global(svg) {
		flex: none;
	}

	.primary {
		background: var(--color-primary);
		color: var(--color-on-primary);
	}

	.amber {
		background: var(--color-amber);
		color: var(--color-text);
	}

	.secondary {
		background: var(--color-secondary);
		color: var(--color-text);
	}

	.danger {
		background: var(--color-danger-bg);
		color: var(--color-danger);
	}

	.button[aria-disabled='true'] {
		cursor: default;
		opacity: 0.6;
	}

	.button:disabled {
		background: var(--color-sunken);
		color: var(--color-muted);
		cursor: default;
	}
</style>
