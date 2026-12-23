<script lang="ts">
	import { enhance } from '$app/forms';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import TextField from '#lib/components/TextField.svelte';
	import { focusResult } from '#lib/focusResult.js';
	let {
		action,
		values,
		errors
	}: {
		action?: string;
		values?: { name: string; unit: string; lowAt: number | string };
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
	<div class="fields" class:pair={action}>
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
	</div>
	<Button variant={action ? 'secondary' : 'primary'} loading={submitting}>
		{submitting ? 'Bezig met opslaan…' : 'Opslaan'}
	</Button>
</form>

<style>
	form,
	.fields {
		display: grid;
		gap: 1rem;
	}

	.pair {
		grid-template-columns: repeat(2, minmax(0, 1fr));
		align-items: start;
		gap: 0.75rem;
	}
</style>
