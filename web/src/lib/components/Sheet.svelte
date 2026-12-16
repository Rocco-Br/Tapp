<script lang="ts">
	import type { Snippet } from 'svelte';

	let {
		open = $bindable(false),
		label,
		children
	}: { open?: boolean; label: string; children: Snippet } = $props();

	let dialog: HTMLDialogElement;

	$effect(() => {
		if (open && !dialog.open) dialog.showModal();
		if (!open && dialog.open) dialog.close();
	});
</script>

<dialog
	bind:this={dialog}
	aria-label={label}
	onclose={() => (open = false)}
	onclick={(event) => event.target === dialog && dialog.close()}
>
	<div class="content">
		{#if open}{@render children()}{/if}
	</div>
</dialog>

<style>
	dialog {
		width: 100%;
		max-width: 100%;
		max-height: 90dvh;
		margin: auto 0 0;
		padding: 0;
		border: 0;
		border-radius: 1.25rem 1.25rem 0 0;
		background: var(--color-surface);
		color: var(--color-text);
	}

	dialog::backdrop {
		background: rgb(0 0 0 / 0.4);
	}

	.content {
		padding: 1.5rem 1.25rem calc(1.5rem + env(safe-area-inset-bottom));
	}

	.content::before {
		content: '';
		display: block;
		width: 2.5rem;
		height: 0.25rem;
		margin: -0.75rem auto 1rem;
		border-radius: 999px;
		background: var(--color-border);
	}

	@media (min-width: 64rem) {
		dialog {
			width: 32.5rem;
			margin: auto;
			border-radius: 1.25rem;
		}

		.content {
			padding: 2rem;
		}

		.content::before {
			display: none;
		}
	}
</style>
