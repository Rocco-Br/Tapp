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
		<h1>Proost, {data.user.username}</h1>
	</OrderMenu>
{:else}
	<NoEvent />
{/if}

<style>
	h1 {
		margin-bottom: 0.25rem;
		overflow-wrap: anywhere;
	}

	@media (min-width: 64rem) {
		h1 {
			margin-bottom: 0.375rem;
			font-size: 2.5rem;
		}
	}
</style>
