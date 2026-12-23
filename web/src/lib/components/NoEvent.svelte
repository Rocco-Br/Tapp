<script lang="ts">
	import { invalidateAll } from '$app/navigation';
	import Button from './Button.svelte';
	import StatusGlass from './StatusGlass.svelte';

	let {
		text = 'Zodra de bar opengaat, kun je hier bestellen.',
		link = null
	}: { text?: string; link?: { href: string; label: string } | null } = $props();

	$effect(() => {
		const timer = setInterval(() => void invalidateAll(), 15_000);
		return () => clearInterval(timer);
	});
</script>

<section class="no-event on-tint">
	<div class="glasses">
		<StatusGlass level="empty" height="5.25em" />
		<StatusGlass level="empty" height="8.125em" />
		<StatusGlass level="empty" height="5.25em" />
	</div>
	<h1>Er loopt nu geen event</h1>
	<p>{text} Deze pagina ververst vanzelf.</p>
	{#if link}
		<Button variant="secondary" href={link.href}>{link.label}</Button>
	{/if}
</section>

<style>
	.no-event {
		display: flex;
		flex-direction: column;
		align-items: center;
		justify-content: center;
		gap: 1.125rem;
		min-height: calc(100dvh - 3.5rem - var(--tabbar-height) - 1.375rem);
		padding: 2.5rem 1.625rem;
		border-radius: 2rem;
		background: var(--color-tint-beer);
		text-align: center;
	}

	.glasses {
		display: flex;
		align-items: flex-end;
		gap: 0.75em;
	}

	h1 {
		margin: 0.875rem 0 0;
	}

	p {
		margin: 0;
		font-size: var(--size-large);
		line-height: 1.45;
	}

	.no-event > :global(.button) {
		width: auto;
	}

	@media (min-width: 64rem) {
		.no-event {
			gap: 1.25rem;
			min-height: min(43.125rem, 100dvh - 7.375rem);
			border-radius: 2.5rem;
		}

		.glasses {
			font-size: 1.45rem;
		}

		h1 {
			margin-top: 1.125rem;
			font-size: 2.75rem;
		}

		p {
			font-size: var(--size-h4);
		}
	}
</style>
