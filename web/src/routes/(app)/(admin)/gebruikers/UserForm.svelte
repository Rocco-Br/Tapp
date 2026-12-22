<script lang="ts">
	import { enhance } from '$app/forms';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import ConfirmDialog from '#lib/components/ConfirmDialog.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import SegmentedControl from '#lib/components/SegmentedControl.svelte';
	import Switch from '#lib/components/Switch.svelte';
	import TextField from '#lib/components/TextField.svelte';
	import type { components } from '#lib/api/schema.js';
	import { roleLabels } from '#lib/session.js';

	type Errors = { username?: string; password?: string; form?: string };

	type User = components['schemas']['UserDto'];

	let {
		user,
		values,
		self = false,
		saved = false,
		passwordSet = false,
		refused = false,
		errors
	}: {
		user?: User;
		values?: Omit<User, 'id' | 'hasOrders'>;
		self?: boolean;
		saved?: boolean;
		passwordSet?: boolean;
		refused?: boolean;
		errors?: Errors;
	} = $props();

	const current = $derived(values ?? user);
	const id = $props.id();

	const roles = ['Guest', 'Employee', 'Admin'].map((value) => ({
		value,
		label: roleLabels[value]
	}));
	let submitting = $state(false);
	let settingPassword = $state(false);
</script>

<a class="back" href="/gebruikers"><Icon name="chevron-left" />Gebruikers</a>

<section class="card">
	<h2>{user ? 'Gebruiker wijzigen' : 'Nieuwe gebruiker'}</h2>
	<form
		method="POST"
		action={user ? '?/save' : undefined}
		use:enhance={() => {
			submitting = true;
			return async ({ update }) => {
				await update({ reset: false });
				submitting = false;
			};
		}}
	>
		{#if errors?.form}
			<Alert>{errors.form}</Alert>
		{:else if saved}
			<Alert variant="ok">Gebruiker opgeslagen</Alert>
		{/if}
		{#if self}
			<p class="self muted">
				Dit is je eigen account. Je gegevens bekijk je onder <a href="/account">Account</a>.
			</p>
		{/if}
		<TextField
			label="Gebruikersnaam"
			name="username"
			autocomplete="off"
			required
			maxlength={256}
			readonly={self}
			value={current?.username ?? ''}
			error={errors?.username}
		/>
		{#if !user}
			<TextField
				label="Wachtwoord"
				name="password"
				type="password"
				autocomplete="new-password"
				required
				error={errors?.password}
			/>
		{/if}
		<SegmentedControl
			legend="Rol"
			name="role"
			options={roles}
			value={current?.role ?? 'Guest'}
			disabled={self}
		/>
		<Switch
			label="18 jaar of ouder"
			description="Bepaalt of {user?.username ?? 'de gebruiker'} 18+-producten kan bestellen."
			name="is18Plus"
			checked={current?.is18Plus ?? false}
			disabled={self}
		/>
		{#if !self}
			<Button loading={submitting}>{submitting ? 'Bezig met opslaan…' : 'Opslaan'}</Button>
		{/if}
	</form>
	{#if user && !self}
		<form
			class="password"
			method="POST"
			action="?/password"
			use:enhance={() => {
				settingPassword = true;
				return async ({ update }) => {
					await update();
					settingPassword = false;
				};
			}}
		>
			<h3>Nieuw wachtwoord</h3>
			{#if passwordSet}
				<Alert variant="ok">Wachtwoord ingesteld</Alert>
			{/if}
			<TextField
				label="Nieuw wachtwoord"
				name="password"
				type="password"
				autocomplete="new-password"
				required
				error={errors?.password}
			/>
			<Button variant="secondary" loading={settingPassword}>
				{settingPassword ? 'Bezig met instellen…' : 'Wachtwoord instellen'}
			</Button>
		</form>
		<div class="delete">
			<ConfirmDialog
				disabled={user.hasOrders}
				aria-describedby={user.hasOrders ? `${id}-has-orders` : undefined}
				trigger="Gebruiker verwijderen"
				icon="trash"
				title="{user.username} verwijderen?"
				confirm="Verwijderen"
				action="?/delete"
			>
				{user.username} kan daarna niet meer inloggen. Dit kun je niet ongedaan maken.
			</ConfirmDialog>
			{#if user.hasOrders}
				<p id="{id}-has-orders" class="muted" role={refused ? 'alert' : undefined}>
					Kan niet: {user.username} heeft al bestellingen geplaatst.
				</p>
			{/if}
		</div>
	{/if}
</section>

<style>
	.back {
		display: inline-flex;
		align-items: center;
		gap: 0.25rem;
		min-height: 2.75rem;
		margin: -0.75rem 0 0.5rem -0.5rem;
		font-weight: 500;
		text-decoration: none;
	}

	.card {
		border: 0;
	}

	h2 {
		margin: 0 0 1.5rem;
		font-size: var(--size-h1);
		line-height: 1.2;
	}

	form {
		display: grid;
		gap: 1.25rem;
	}

	.password {
		margin-top: 1.5rem;
		padding-top: 1.5rem;
		border-top: 1px solid var(--color-border);
	}

	h3 {
		margin: 0;
		font-size: var(--size-body);
	}

	.delete {
		margin-top: 1.5rem;
		padding-top: 1.5rem;
		border-top: 1px solid var(--color-border);
	}

	.delete p {
		margin: 0.5rem 0 0;
		font-size: var(--size-small);
	}

	.self {
		margin: 0;
		font-size: var(--size-small);
	}

	@media (min-width: 64rem) {
		.back {
			display: none;
		}

		.card {
			padding: 1.5rem;
			border: 1px solid var(--color-border);
		}

		h2 {
			font-size: var(--size-h3);
		}
	}
</style>
