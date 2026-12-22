<script lang="ts">
	import Icon from '#lib/components/Icon.svelte';
	import OrderMenu from '#lib/components/OrderMenu.svelte';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>Bestellen namens {data.guest.username} · Tapp</title>
</svelte:head>

{#key data.guest.id}
	<OrderMenu
		menu={data.menu}
		owner="{data.user.username}:{data.guest.id}"
		allow18={data.guest.is18Plus}
		guest={data.guest.username}
	>
		<div class="bar">
			<Icon name="user" size={20} />
			<h1>
				Je bestelt namens {data.guest.username} ({data.guest.is18Plus ? '18+' : 'onder 18'})
			</h1>
			<a href="/bestellen">Andere gast</a>
		</div>
	</OrderMenu>
{/key}

<style>
	.bar {
		display: flex;
		align-items: center;
		gap: 0.75rem;
		margin-bottom: 1rem;
		padding: 0 1rem 0 0.75rem;
		border-radius: var(--radius);
		background: var(--color-sunken);
		font-size: var(--size-small);
		font-weight: 600;
	}

	.bar > :global(svg) {
		flex: none;
	}

	h1 {
		flex: 1;
		min-width: 0;
		margin: 0;
		padding: 0.5rem 0;
		font-size: inherit;
		font-weight: inherit;
		line-height: inherit;
		overflow-wrap: anywhere;
	}

	a {
		display: flex;
		align-items: center;
		min-height: 2.75rem;
		text-decoration: none;
		white-space: nowrap;
	}
</style>
