<script lang="ts">
	import { enhance } from '$app/forms';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import ConfirmDialog from '#lib/components/ConfirmDialog.svelte';
	import Panel from '#lib/components/Panel.svelte';
	import SegmentedControl from '#lib/components/SegmentedControl.svelte';
	import Switch from '#lib/components/Switch.svelte';
	import TextField from '#lib/components/TextField.svelte';
	import { focusResult } from '#lib/focusResult.js';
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

<Panel
	back="/gebruikers"
	backLabel="Gebruikers"
	title={user ? 'Gebruiker wijzigen' : 'Nieuwe gebruiker'}
>
	{#if user}
		<span class="avatar" aria-hidden="true">{user.username[0]}</span>
	{/if}
	<form
		method="POST"
		action={user ? '?/save' : undefined}
		novalidate
		use:enhance={() => {
			submitting = true;
			return async ({ formElement, result, update }) => {
				await update({ reset: false });
				submitting = false;
				await focusResult(formElement, result);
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
		<section>
			<h3 class="sr-only">Nieuw wachtwoord</h3>
			<form
				method="POST"
				action="?/password"
				novalidate
				use:enhance={() => {
					settingPassword = true;
					return async ({ formElement, result, update }) => {
						await update();
						settingPassword = false;
						await focusResult(formElement, result);
					};
				}}
			>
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
		</section>
		<section>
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
		</section>
	{/if}
</Panel>

<style>
	:global(.panel:has(> .avatar)) {
		grid-template-columns: auto minmax(0, 1fr);
		align-items: center;
		column-gap: 0.875rem;
	}

	:global(.panel:has(> .avatar) > *) {
		grid-column: 1 / -1;
	}

	:global(.panel:has(> .avatar) > h2) {
		grid-column: 2;
	}

	.avatar {
		grid-area: 1 / 1;
		width: 3.75rem;
		height: 3.75rem;
		background: var(--color-amber);
		font-size: 1.5625rem;
	}

	form {
		display: grid;
		gap: 1.125rem;
		overflow-wrap: anywhere;
	}

	section form {
		gap: 0.875rem;
	}

	section p {
		margin: 0.5rem 0 0;
		font-size: var(--size-small);
		overflow-wrap: anywhere;
	}

	.self {
		margin: 0;
		font-size: var(--size-small);
	}
</style>
