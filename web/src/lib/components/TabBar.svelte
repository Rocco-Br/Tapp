<script lang="ts">
	import { page } from '$app/state';
	import { isItemActive, type NavItem } from '#lib/session.js';
	import Icon from './Icon.svelte';

	let { items }: { items: NavItem[] } = $props();
</script>

<nav class="tabbar" aria-label="Tabbalk">
	{#each items as item (item.href)}
		<a
			href={item.href}
			aria-current={isItemActive(page.url.pathname, item) ? 'page' : undefined}
		>
			<Icon name={item.icon} size={22} stroke={2} />
			{item.label}
		</a>
	{/each}
</nav>

<style>
	.tabbar {
		position: fixed;
		inset: auto 0 0;
		display: flex;
		height: var(--tabbar-height);
		padding-bottom: env(safe-area-inset-bottom);
		border-top: 2px solid var(--color-border);
		background: var(--color-surface);
	}

	a {
		display: flex;
		flex: 1;
		flex-direction: column;
		align-items: center;
		justify-content: center;
		gap: 0.1875rem;
		color: var(--color-muted);
		font-size: var(--size-tab);
		font-weight: 700;
		text-decoration: none;
	}

	a:focus-visible {
		border-radius: var(--radius);
		outline-offset: -3px;
	}

	a[aria-current='page'] {
		color: var(--color-text);
		font-weight: 900;
	}

	@media (min-width: 64rem) {
		.tabbar {
			display: none;
		}
	}
</style>
