<script lang="ts">
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>Bestellen · Tapp</title>
</svelte:head>

{#if data.guests.length}
	<p class="muted">Kies een gast om te bestellen.</p>
{/if}

<style>
	p {
		margin: 0;
		padding: 2.5rem 1.25rem;
		border-radius: var(--radius-panel);
		background: var(--color-panel);
		text-align: center;
	}
</style>
