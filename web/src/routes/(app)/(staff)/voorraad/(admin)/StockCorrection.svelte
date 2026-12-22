<script lang="ts">
	import { enhance } from '$app/forms';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import TextField from '#lib/components/TextField.svelte';
	import { focusResult } from '#lib/focusResult.js';

	let {
		values,
		done = false,
		errors
	}: {
		values?: { delta: string; reason: string };
		done?: boolean;
		errors?: { delta?: string; reason?: string; form?: string };
	} = $props();

	const reasons = ['Aangevuld', 'Kapot', 'Weggegooid', 'Telling'];
	let reason = $derived(values?.reason ?? '');
	let submitting = $state(false);
</script>

<form
	method="POST"
	action="?/correct"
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
	{#if errors?.form}
		<Alert>{errors.form}</Alert>
	{:else if done}
		<Alert variant="ok">Voorraad bijgewerkt</Alert>
	{/if}
	<div class="fields">
		<TextField
			label="Aantal"
			name="delta"
			autocomplete="off"
			placeholder="+24 of −2"
			required
			value={values?.delta ?? ''}
			error={errors?.delta}
		/>
		<TextField
			label="Reden"
			name="reason"
			autocomplete="off"
			required
			maxlength={200}
			bind:value={reason}
			error={errors?.reason}
		/>
	</div>
	<div class="reasons" role="group" aria-label="Snelle redenen">
		{#each reasons as quick (quick)}
			<button type="button" aria-pressed={reason === quick} onclick={() => (reason = quick)}>
				{quick}
			</button>
		{/each}
	</div>
	<Button loading={submitting}>{submitting ? 'Bezig met opslaan…' : 'Correctie opslaan'}</Button>
</form>

<style>
	form {
		display: grid;
		gap: 1rem;
	}

	.fields {
		display: grid;
		grid-template-columns: minmax(0, 2fr) minmax(0, 3fr);
		align-items: start;
		gap: 0.75rem;
	}

	.reasons {
		display: flex;
		flex-wrap: wrap;
		gap: 0.5rem;
	}

	button {
		min-height: 2.75rem;
		padding: 0 1rem;
		border: 1px solid var(--color-border);
		border-radius: 999px;
		background: var(--color-surface);
		color: var(--color-text);
		font-size: var(--size-small);
		cursor: pointer;
	}

	button[aria-pressed='true'] {
		border-color: var(--color-primary);
		background: var(--color-primary);
		color: var(--color-on-primary);
	}
</style>
