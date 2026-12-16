<script lang="ts">
	import { page } from '$app/state';
	import Alert from '#lib/components/Alert.svelte';

	const placed = $derived(page.url.searchParams.get('geplaatst'));
</script>

<svelte:head>
	<title>Mijn bestellingen · Tapp</title>
</svelte:head>

<h1>Mijn bestellingen</h1>
{#if placed}
	<Alert variant="ok">Bestelling #{placed} geplaatst</Alert>
{/if}
