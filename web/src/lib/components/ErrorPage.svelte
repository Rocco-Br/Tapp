<script lang="ts">
	import { page } from '$app/state';
	import { homeFor, type User } from '#lib/session.js';
	import Button from './Button.svelte';
	import Icon from './Icon.svelte';

	const user = $derived(page.data.user as User | undefined);
	const missing = $derived(page.status === 404);
	const title = $derived(missing ? 'Niet gevonden' : 'Tapp is even niet bereikbaar');
</script>

<svelte:head>
	<title>{title} · Tapp</title>
</svelte:head>

<section>
	<span class="icon"><Icon name={missing ? 'search' : 'alert'} size={32} /></span>
	<h1>{title}</h1>
	<p class="muted">{missing ? page.error?.message : 'Probeer het zo opnieuw.'}</p>
	{#if !missing}
		<Button onclick={() => location.reload()}>Opnieuw proberen</Button>
	{/if}
	{#if user}
		<Button variant={missing ? 'primary' : 'secondary'} href={homeFor(user)}>
			Naar beginscherm
		</Button>
	{/if}
</section>

<style>
	section {
		display: grid;
		justify-items: center;
		gap: 0.75rem;
		max-width: 20rem;
		margin: 6rem auto 0;
		text-align: center;
	}

	.icon {
		display: grid;
		place-items: center;
		width: 5.5rem;
		height: 5.5rem;
		margin-bottom: 0.75rem;
		border-radius: 50%;
		background: var(--color-sunken);
		color: var(--color-muted);
	}

	h1 {
		margin: 0;
		font-size: var(--size-h2);
	}

	p {
		margin: 0 0 0.75rem;
		font-size: var(--size-small);
	}
</style>
