<script lang="ts">
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>Voorraad · Tapp</title>
</svelte:head>

{#if data.user.role === 'Admin'}
	<p class="muted">Kies een voorraaditem om te wijzigen.</p>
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
