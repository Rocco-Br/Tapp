<script lang="ts">
	import type { Snippet } from 'svelte';
	import type { HTMLButtonAttributes } from 'svelte/elements';
	import { enhance } from '$app/forms';
	import { invalidateAll } from '$app/navigation';
	import Button from './Button.svelte';
	import type { IconName } from './icons';

	let {
		trigger,
		icon,
		title,
		confirm,
		action,
		fields = {},
		onopen,
		children,
		...rest
	}: HTMLButtonAttributes & {
		trigger: string;
		icon?: IconName;
		title: string;
		confirm: string;
		action: string;
		fields?: Record<string, string | number>;
		onopen?: () => void;
		children: Snippet;
	} = $props();

	const id = $props.id();
	let dialog: HTMLDialogElement;
	let submitting = $state(false);

	function open() {
		dialog.showModal();
		onopen?.();
	}
</script>

<Button {...rest} type="button" variant="danger" {icon} onclick={open}>
	{trigger}
</Button>

<dialog bind:this={dialog} aria-labelledby="{id}-title">
	<h2 id="{id}-title">{title}</h2>
	<p>{@render children()}</p>
	<form
		method="POST"
		{action}
		use:enhance={() => {
			submitting = true;
			return async ({ result, update }) => {
				dialog?.close();
				await update({ navigate: false });
				if (result.type === 'failure') await invalidateAll();
				submitting = false;
			};
		}}
	>
		{#each Object.entries(fields) as [name, value] (name)}
			<input type="hidden" {name} {value} />
		{/each}
		<Button type="button" variant="secondary" onclick={() => dialog.close()}>Terug</Button>
		<Button variant="danger" loading={submitting}>{confirm}</Button>
	</form>
</dialog>

<style>
	dialog {
		width: min(100% - 2rem, 26.25rem);
		padding: 1.5rem;
		border: 0;
		border-radius: var(--radius-panel);
		background: var(--color-surface);
		color: var(--color-text);
	}

	dialog::backdrop {
		background: var(--color-scrim);
	}

	h2 {
		margin: 0 0 0.875rem;
		font-size: 1.5rem;
		overflow-wrap: anywhere;
	}

	p {
		margin: 0 0 1.125rem;
		color: var(--color-muted-strong);
	}

	form {
		display: grid;
		grid-template-columns: 1fr 1fr;
		gap: 0.625rem;
	}
</style>
