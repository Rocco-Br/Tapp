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
		padding: 2rem 1.5rem;
		border: 1px dashed var(--color-border);
		border-radius: var(--radius);
		text-align: center;
	}
</style>
