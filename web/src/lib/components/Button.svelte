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
		variant?: 'primary' | 'secondary' | 'danger';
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
	{#if icon}<Icon name={icon} size={18} />{/if}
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
		min-height: 3rem;
		padding: 0 1rem;
		border-radius: var(--radius);
		font-size: var(--size-button);
		font-weight: 600;
		text-decoration: none;
		cursor: pointer;
	}

	.button:disabled,
	.button[aria-disabled='true'] {
		cursor: default;
		opacity: 0.6;
	}

	.primary {
		border: 0;
		background: var(--color-primary);
		color: var(--color-on-primary);
	}

	.secondary {
		border: 1px solid var(--color-border);
		background: var(--color-surface);
		color: var(--color-text);
	}

	.danger {
		border: 1px solid var(--color-danger);
		background: var(--color-surface);
		color: var(--color-danger);
	}
</style>
