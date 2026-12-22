<script lang="ts">
	import { invalidateAll } from '$app/navigation';
	import Button from './Button.svelte';
	import Icon from './Icon.svelte';

	let {
		text = 'Zodra de bar opengaat, kun je hier bestellen.',
		link = { href: '/mijn-bestellingen', label: 'Mijn bestellingen' }
	}: { text?: string; link?: { href: string; label: string } | null } = $props();

	$effect(() => {
		const timer = setInterval(() => void invalidateAll(), 15_000);
		return () => clearInterval(timer);
	});
</script>

<section class="no-event">
	<span class="icon"><Icon name="calendar" size={32} /></span>
	<h1>Er loopt nu geen event</h1>
	<p class="muted">{text} Deze pagina ververst vanzelf.</p>
	{#if link}
		<Button variant="secondary" href={link.href}>{link.label}</Button>
	{/if}
</section>

<style>
	.no-event {
		display: grid;
		justify-items: center;
		max-width: 20rem;
		margin: 6rem auto 0;
		text-align: center;
	}

	.icon {
		display: grid;
		place-items: center;
		width: 5.5rem;
		height: 5.5rem;
		margin-bottom: 1.5rem;
		border-radius: 50%;
		background: var(--color-sunken);
		color: var(--color-muted);
	}

	h1 {
		margin: 0 0 0.5rem;
		font-size: var(--size-h2);
	}

	p {
		margin: 0 0 1.5rem;
		font-size: var(--size-small);
	}
</style>
