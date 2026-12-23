<script lang="ts">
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
			<span class="avatar" aria-hidden="true">{data.guest.username[0]}</span>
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
		margin-bottom: 0.375rem;
		padding: 0.625rem 0.75rem;
		border-radius: var(--radius-row);
		background: var(--color-primary);
		color: var(--color-on-primary);
	}

	.avatar {
		width: 2.5rem;
		height: 2.5rem;
		background: var(--color-amber);
		color: var(--color-text);
		font-size: var(--size-large);
	}

	h1 {
		flex: 1;
		min-width: 0;
		margin: 0;
		font-size: var(--size-large);
		font-weight: 800;
		line-height: 1.25;
		letter-spacing: normal;
		overflow-wrap: anywhere;
	}

	a {
		display: flex;
		flex: none;
		align-items: center;
		min-height: 2.75rem;
		padding: 0 0.875rem;
		border-radius: var(--radius-pill);
		background: var(--color-surface);
		color: var(--color-text);
		font-size: var(--size-small);
		font-weight: 800;
		text-decoration: none;
	}

	a:focus-visible {
		outline-offset: -4px;
	}

	@media (min-width: 64rem) {
		a {
			display: none;
		}
	}
</style>
