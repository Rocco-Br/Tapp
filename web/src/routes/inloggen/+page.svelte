<script lang="ts">
	import { enhance } from '$app/forms';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import Logo from '#lib/components/Logo.svelte';
	import TextField from '#lib/components/TextField.svelte';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
	let submitting = $state(false);
</script>

<svelte:head>
	<title>Inloggen · Tapp</title>
</svelte:head>

<main>
	<header>
		<Logo big />
		<h1>tapp</h1>
		<p class="muted">Log in om te bestellen</p>
	</header>

	<form
		method="POST"
		use:enhance={() => {
			submitting = true;
			return async ({ update }) => {
				await update();
				submitting = false;
			};
		}}
	>
		{#if form?.message}
			<Alert>{form.message}</Alert>
		{:else if data.expired}
			<Alert>Je bent uitgelogd. Log opnieuw in.</Alert>
		{/if}
		<TextField
			label="Gebruikersnaam"
			name="username"
			autocomplete="username"
			required
			value={form?.username ?? ''}
		/>
		<TextField
			label="Wachtwoord"
			name="password"
			type="password"
			autocomplete="current-password"
			required
			error={form?.wrongPassword ? 'Controleer je wachtwoord' : undefined}
		/>
		<Button loading={submitting}>{submitting ? 'Bezig met inloggen…' : 'Inloggen'}</Button>
	</form>

	<p class="muted hint">Geen account? Vraag het aan de gastheer.</p>
</main>

<style>
	main {
		display: grid;
		gap: 2rem;
		max-width: 26rem;
		margin: 0 auto;
		padding: 7.5rem 1.5rem 2rem;
	}

	header {
		display: grid;
		justify-items: center;
		text-align: center;
	}

	h1 {
		margin: 1rem 0 0;
	}

	header p {
		margin: 0;
	}

	form {
		display: grid;
		gap: 1.25rem;
	}

	form :global(.button) {
		margin-top: 0.75rem;
	}

	.hint {
		margin: 0;
		font-size: var(--size-label);
		text-align: center;
	}
</style>
