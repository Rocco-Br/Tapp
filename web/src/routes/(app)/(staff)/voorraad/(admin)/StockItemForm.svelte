<script lang="ts">
	import { enhance } from '$app/forms';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import TextField from '#lib/components/TextField.svelte';
	import { focusResult } from '#lib/focusResult.js';
	let {
		action,
		values,
		saved = false,
		errors
	}: {
		action?: string;
		values?: { name: string; unit: string; lowAt: number | string };
		saved?: boolean;
		errors?: { name?: string; unit?: string; lowAt?: string; form?: string };
	} = $props();

	let submitting = $state(false);
</script>

<form
	method="POST"
	{action}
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
		<Alert variant="ok">Voorraaditem opgeslagen</Alert>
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
	<TextField
		label="Eenheid"
		name="unit"
		autocomplete="off"
		placeholder="fles, stuk, ml"
		required
		maxlength={50}
		value={values?.unit ?? ''}
		error={errors?.unit}
	/>
	<TextField
		label="Bijna op bij"
		name="lowAt"
		type="number"
		inputmode="numeric"
		min={0}
		required
		value={values?.lowAt ?? 5}
		error={errors?.lowAt}
	/>
	<Button loading={submitting}>{submitting ? 'Bezig met opslaan…' : 'Opslaan'}</Button>
</form>

<style>
	form {
		display: grid;
		gap: 1.25rem;
	}
</style>
