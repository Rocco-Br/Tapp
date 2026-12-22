<script lang="ts">
	import NoEvent from '#lib/components/NoEvent.svelte';
	import OrderMenu from '#lib/components/OrderMenu.svelte';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>Menu · Tapp</title>
</svelte:head>

{#if data.event}
	<OrderMenu menu={data.menu} owner={data.user.username} allow18={data.user.is18Plus}>
		<h1>Menu</h1>
		<p class="muted">{data.event.name} · max. 10 stuks per keer</p>
	</OrderMenu>
{:else}
	<NoEvent />
{/if}

<style>
	h1 {
		margin-bottom: 0.25rem;
	}

	p {
		margin: 0 0 1rem;
		font-size: var(--size-small);
	}
</style>
