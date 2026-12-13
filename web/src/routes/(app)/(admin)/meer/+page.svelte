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

<h2 class="section-label">Beheer</h2>
<ul class="card">
	{#each adminItems as item (item.href)}
		<li>
			<a href={item.href}>
				<Icon name={item.icon} />
				<span class="label">{item.label}</span>
				<Icon name="chevron-right" />
			</a>
		</li>
	{/each}
</ul>

<h2 class="section-label">Account</h2>
<ul class="card">
	<li>
		<a href="/account">
			<Icon name="user" />
			<span class="label">Account</span>
			<span class="muted">{data.user.username}</span>
			<Icon name="chevron-right" />
		</a>
	</li>
	<li>
		<form method="POST" action="/uitloggen">
			<button class="logout">
				<Icon name="logout" /><span class="label">Uitloggen</span>
			</button>
		</form>
	</li>
</ul>

<style>
	ul {
		margin: 0;
		padding: 0;
		list-style: none;
	}

	li + li {
		border-top: 1px solid var(--color-border);
	}

	a,
	button {
		display: flex;
		align-items: center;
		gap: 1rem;
		width: 100%;
		min-height: 3.5rem;
		padding: 0 1rem;
		border: 0;
		background: none;
		color: var(--color-muted);
		text-align: left;
		text-decoration: none;
		cursor: pointer;
	}

	.label {
		flex: 1;
		color: var(--color-text);
		font-weight: 600;
	}

	.muted {
		font-size: var(--size-small);
	}

	.logout,
	.logout .label {
		color: var(--color-danger);
	}
</style>
