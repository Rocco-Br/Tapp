<script lang="ts">
	import Icon from '#lib/components/Icon.svelte';
	import { adminItems } from '#lib/session.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>Meer · Tapp</title>
</svelte:head>

<h1>Meer</h1>

<h2>Beheer</h2>
<ul>
	{#each adminItems as item (item.href)}
		<li>
			<a href={item.href}>
				<span class="icon"><Icon name={item.icon} stroke={2.2} /></span>
				<span class="label">{item.label}</span>
				<Icon name="chevron-right" size={20} />
			</a>
		</li>
	{/each}
</ul>

<h2>Account</h2>
<ul>
	<li>
		<a href="/account">
			<span class="icon"><Icon name="user" stroke={2.2} /></span>
			<span class="label">Account</span>
			<span class="username">{data.user.username}</span>
			<Icon name="chevron-right" size={20} />
		</a>
	</li>
	<li>
		<form method="POST" action="/uitloggen">
			<button>
				<span class="icon"><Icon name="logout" stroke={2.2} /></span>
				<span class="label">Uitloggen</span>
				<Icon name="chevron-right" size={20} />
			</button>
		</form>
	</li>
</ul>

<style>
	h2 {
		margin: 0.875rem 0;
		font-size: var(--size-h3);
	}

	ul {
		display: grid;
		gap: 0.625rem;
		margin: 0;
		padding: 0;
		list-style: none;
	}

	a,
	button {
		display: flex;
		align-items: center;
		gap: 0.875rem;
		width: 100%;
		min-height: 4.75rem;
		padding: 0.5rem 1rem 0.5rem 0.875rem;
		border: 0;
		border-radius: var(--radius-row);
		background: var(--color-sunken);
		text-align: left;
		text-decoration: none;
		cursor: pointer;
	}

	button {
		background: var(--color-danger-bg);
		color: var(--color-danger);
	}

	a > :global(svg),
	button > :global(svg) {
		flex: none;
	}

	.icon {
		display: grid;
		flex: none;
		place-items: center;
		width: 3rem;
		height: 3rem;
		border-radius: var(--radius);
		background: var(--color-surface);
	}

	.label {
		flex: 1;
		font-size: 1.125rem;
		font-weight: 800;
	}

	.username {
		min-width: 0;
		font-size: var(--size-small);
		font-weight: 700;
		overflow-wrap: anywhere;
	}
</style>
