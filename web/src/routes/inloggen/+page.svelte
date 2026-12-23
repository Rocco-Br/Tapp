<script lang="ts">
	import { enhance } from '$app/forms';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import Drink from '#lib/components/Drink.svelte';
	import Logo from '#lib/components/Logo.svelte';
	import TextField from '#lib/components/TextField.svelte';
	import { focusResult } from '#lib/focusResult.js';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
	let submitting = $state(false);
</script>

<svelte:head>
	<title>Inloggen · Tapp</title>
</svelte:head>

<main>
	<header class:compact={form || data.expired}>
		<div class="brand">
			<h1><Logo /></h1>
			<p>Tap. Pour. Cheers.</p>
		</div>
		<div class="drinks">
			<Drink name="wine" height="6.5em" />
			<Drink name="beer" height="8em" />
			<Drink name="soda" height="6.375em" />
			<Drink name="tulip" height="7.125em" />
		</div>
	</header>

	<div class="login">
		<form
			method="POST"
			novalidate
			use:enhance={() => {
				submitting = true;
				return async ({ formElement, result, update }) => {
					await update();
					submitting = false;
					await focusResult(formElement, result);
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
				autocapitalize="none"
				autocorrect="off"
				required
				value={form?.username ?? ''}
				error={form?.errors?.username}
			/>
			<TextField
				label="Wachtwoord"
				name="password"
				type="password"
				autocomplete="current-password"
				required
				error={form?.errors?.password}
			/>
			<Button loading={submitting}>{submitting ? 'Bezig met inloggen…' : 'Inloggen'}</Button>
		</form>
		<p class="muted hint">Geen account? Vraag het aan de gastheer.</p>
	</div>
</main>

<style>
	main {
		display: flex;
		flex-direction: column;
		min-height: 100dvh;
	}

	header {
		display: flex;
		flex-direction: column;
		align-items: center;
		justify-content: space-between;
		gap: 1rem;
		min-height: min(24.5rem, 46.5dvh);
		padding: min(3.5rem, 6.6dvh) 0 1.625rem;
		border-radius: 0 0 2.25rem 2.25rem;
		background: var(--color-tint-beer);
	}

	.compact {
		min-height: 18.75rem;
		padding-top: 1.75rem;
	}

	.brand {
		display: grid;
		justify-items: center;
		gap: 0.625rem;
	}

	h1 {
		--logo-height: 4.125rem;

		margin: 0;
	}

	p {
		margin: 0;
	}

	.brand p {
		font-size: 1.125rem;
		font-weight: 800;
	}

	.drinks {
		display: flex;
		align-items: flex-end;
		gap: 0.5em;
		font-size: min(1rem, 4.1vw);
	}

	.login {
		display: grid;
		flex: 1;
		align-content: center;
		gap: 1rem;
		width: 100%;
		max-width: 28rem;
		margin: 0 auto;
		padding: 1.5rem;
	}

	form {
		display: grid;
		gap: 1rem;
	}

	form :global(.button) {
		margin-top: 0.375rem;
	}

	.hint {
		font-size: var(--size-label);
		text-align: center;
	}

	@media (min-width: 64rem) {
		main {
			flex-direction: row;
		}

		header {
			flex: 1.2 1 26.25rem;
			justify-content: center;
			gap: 4.375rem;
			padding: 3rem 1.5rem;
			border-radius: 0 3rem 3rem 0;
		}

		.brand {
			gap: 0.875rem;
		}

		h1 {
			--logo-height: 6.25rem;
		}

		.brand p {
			font-size: 1.5rem;
		}

		.drinks {
			font-size: min(1.625rem, 2.05vw);
		}

		.login {
			flex: 1 1 23.75rem;
			max-width: none;
			gap: 1.125rem;
			padding: 3rem 1.5rem;
		}

		form {
			gap: 1.125rem;
			width: 100%;
			max-width: 23.75rem;
			margin: 0 auto;
		}

		.hint {
			font-size: var(--size-small);
		}
	}
</style>
