<script lang="ts">
	import { enhance } from '$app/forms';
	import { invalidateAll } from '$app/navigation';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import SegmentedControl from '#lib/components/SegmentedControl.svelte';
	import TextField from '#lib/components/TextField.svelte';
	import { focusResult } from '#lib/focusResult.js';

	let {
		values,
		errors
	}: {
		values?: { name: string; stock: string };
		errors?: { name?: string; form?: string };
	} = $props();

	let submitting = $state(false);
</script>

<form
	class="card"
	method="POST"
	action="?/start"
	novalidate
	use:enhance={() => {
		submitting = true;
		return async ({ formElement, result, update }) => {
			await update();
			if (result.type === 'failure' && result.status === 409) await invalidateAll();
			submitting = false;
			await focusResult(formElement, result);
		};
	}}
>
	<h2>Nieuw event starten</h2>
	{#if errors?.form}
		<Alert>{errors.form}</Alert>
	{/if}
	<TextField
		label="Naam"
		name="name"
		autocomplete="off"
		required
		maxlength={100}
		value={values?.name ?? ''}
		error={errors?.name}
	/>
	<div class="stock">
		<SegmentedControl
			legend="Voorraad"
			name="stock"
			value={values?.stock ?? 'keep'}
			options={[
				{ value: 'keep', label: 'Voorraad meenemen' },
				{ value: 'reset', label: 'Voorraad op 0 zetten' }
			]}
		/>
		<p class="hint muted">
			Alle hoeveelheden gaan naar 0. Elk item krijgt een regel in het mutatielog.
		</p>
	</div>
	<Button icon="calendar" loading={submitting}>
		{submitting ? 'Bezig met starten…' : 'Event starten'}
	</Button>
</form>

<style>
	form {
		display: grid;
		gap: 1.25rem;
		padding: 1.25rem;
	}

	h2 {
		margin: 0;
		font-size: var(--size-h3);
	}

	.stock {
		display: grid;
		gap: 0.5rem;
	}

	.hint {
		display: none;
		margin: 0;
		font-size: var(--size-small);
	}

	.stock:has(:global(input[value='reset']:checked)) .hint {
		display: block;
	}

	@media (min-width: 64rem) {
		form {
			padding: 1.5rem;
		}
	}
</style>
