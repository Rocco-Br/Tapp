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
		gap: 1.25rem;
		height: 3.5rem;
		padding: 0 1rem;
		background: var(--color-surface);
	}

	.brand {
		flex: none;
		text-decoration: none;
	}

	nav,
	.avatar,
	.event,
	.running + .account {
		display: none;
	}

	.event,
	.username {
		overflow: hidden;
		font-size: var(--size-small);
		text-overflow: ellipsis;
		white-space: nowrap;
	}

	.running {
		display: block;
		margin-left: auto;
		font-weight: 800;
	}

	.account {
		display: flex;
		align-items: center;
		gap: 0.625rem;
		min-width: 0;
		min-height: 2.75rem;
		margin-left: auto;
		font-weight: 800;
		text-decoration: none;
	}

	@media (min-width: 64rem) {
		.topbar {
			height: 4rem;
			padding: 0 2rem;
		}

		nav {
			display: flex;
			flex: none;
			gap: 0.125rem;
			margin-left: 0.75rem;
		}

		nav a {
			display: flex;
			align-items: center;
			min-height: 2.75rem;
			padding: 0 0.875rem;
			border-radius: var(--radius-pill);
			font-weight: 800;
			text-decoration: none;
		}

		nav a[aria-current='page'] {
			background: var(--color-primary);
			color: var(--color-on-primary);
		}

		.event {
			display: block;
			margin-left: auto;
			font-weight: 700;
		}

		.account,
		.running + .account {
			display: flex;
			margin-left: 0;
		}

		.username {
			font-size: var(--size-body);
		}

		.avatar {
			display: inline-grid;
			background: var(--color-amber);
		}
	}
</style>
