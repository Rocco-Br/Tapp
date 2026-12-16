<script lang="ts">
	import { page } from '$app/state';
	import { isActive, type NavItem, type User } from '#lib/session.js';
	import Logo from './Logo.svelte';

	let { user, items, event }: { user: User; items: NavItem[]; event: { name: string } | null } =
		$props();
</script>

<header class="topbar">
	<a class="brand" href="/"><Logo /></a>
	<nav aria-label="Hoofdmenu">
		{#each items as item (item.href)}
			<a
				href={item.href}
				aria-current={isActive(page.url.pathname, item.href) ? 'page' : undefined}
			>
				{item.label}
			</a>
		{/each}
	</nav>
	<span class="event" class:running={event}>{event?.name ?? 'Geen event'}</span>
	<a class="account" href="/account">
		<span class="username">{user.username}</span>
		<span class="avatar" aria-hidden="true">{user.username[0]}</span>
	</a>
</header>

<style>
	.topbar {
		position: sticky;
		top: 0;
		z-index: 1;
		display: flex;
		align-items: center;
		gap: 2rem;
		height: 3.5rem;
		padding: 0 1rem;
		border-bottom: 1px solid var(--color-border);
		background: var(--color-surface);
	}

	.brand {
		text-decoration: none;
	}

	nav,
	.event {
		display: none;
	}

	.account {
		display: flex;
		align-items: center;
		gap: 0.625rem;
		margin-left: auto;
		font-size: var(--size-small);
		font-weight: 600;
		text-decoration: none;
	}

	.username {
		position: absolute;
		width: 1px;
		height: 1px;
		overflow: hidden;
		clip-path: inset(50%);
	}

	@media (min-width: 64rem) {
		.topbar {
			height: 4rem;
			padding: 0 2rem;
		}

		nav {
			display: flex;
			gap: 0.5rem;
		}

		nav a {
			padding: 0.5rem 0.75rem;
			border-radius: 0.5rem;
			color: var(--color-muted);
			font-weight: 500;
			text-decoration: none;
		}

		nav a[aria-current='page'] {
			background: var(--color-accent-bg);
			color: var(--color-text);
			font-weight: 600;
		}

		.event {
			display: block;
			margin-left: auto;
			padding: 0.25rem 0.75rem;
			border-radius: 999px;
			background: var(--color-sunken);
			color: var(--color-muted);
			font-size: var(--size-label);
		}

		.running {
			display: flex;
			align-items: center;
			gap: 0.5rem;
			color: var(--color-text);
			font-weight: 600;
		}

		.running::before {
			content: '';
			width: 0.5rem;
			height: 0.5rem;
			border-radius: 50%;
			background: var(--color-ok);
		}

		.account {
			margin-left: 0;
		}

		.username {
			position: static;
			width: auto;
			height: auto;
			clip-path: none;
		}
	}
</style>
