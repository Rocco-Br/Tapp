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
		border-radius: var(--radius-panel) var(--radius-panel) 0 0;
		background: var(--color-surface);
		color: var(--color-text);
	}

	dialog[open] {
		animation: rise 0.28s cubic-bezier(0.2, 0.9, 0.3, 1);
	}

	@keyframes rise {
		from {
			translate: 0 2.5rem;
		}
	}

	dialog::backdrop {
		background: var(--color-scrim);
	}

	.content {
		padding: 1.25rem 1.25rem calc(1.5rem + env(safe-area-inset-bottom));
	}

	@media (min-width: 64rem) {
		dialog {
			width: 28.75rem;
			margin: auto;
			border-radius: var(--radius-panel);
		}
	}
</style>
