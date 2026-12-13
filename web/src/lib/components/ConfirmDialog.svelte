<script lang="ts">
	import type { Snippet } from 'svelte';
	import { enhance } from '$app/forms';
	import Button from './Button.svelte';
	import type { IconName } from './icons';

	let {
		trigger,
		icon,
		title,
		confirm,
		action,
		children
	}: {
		trigger: string;
		icon?: IconName;
		title: string;
		confirm: string;
		action: string;
		children: Snippet;
	} = $props();

	const id = $props.id();
	let dialog: HTMLDialogElement;
	let submitting = $state(false);
</script>

<Button type="button" variant="danger" {icon} onclick={() => dialog.showModal()}>{trigger}</Button>

<dialog bind:this={dialog} aria-labelledby="{id}-title">
	<h2 id="{id}-title">{title}</h2>
	<p>{@render children()}</p>
	<form
		method="POST"
		{action}
		use:enhance={() => {
			submitting = true;
			return async ({ update }) => {
				dialog.close();
				await update();
				submitting = false;
			};
		}}
	>
		<button type="button" class="cancel" onclick={() => dialog.close()}>Annuleren</button>
		<Button variant="danger" loading={submitting}>{confirm}</Button>
	</form>
</dialog>

<style>
	dialog {
		width: min(100% - 2rem, 24rem);
		padding: 1.5rem;
		border: 0;
		border-radius: var(--radius);
		background: var(--color-surface);
		color: var(--color-text);
	}

	dialog::backdrop {
		background: rgb(0 0 0 / 0.4);
	}

	h2 {
		margin: 0 0 0.5rem;
		font-size: var(--size-h3);
	}

	p {
		margin: 0 0 1.5rem;
		color: var(--color-muted);
		font-size: var(--size-small);
	}

	form {
		display: grid;
		grid-template-columns: 1fr 1fr;
		gap: 0.75rem;
	}

	.cancel {
		min-height: 3rem;
		border: 1px solid var(--color-border);
		border-radius: var(--radius);
		background: var(--color-surface);
		font-size: var(--size-button);
		font-weight: 600;
		cursor: pointer;
	}
</style>
