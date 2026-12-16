<script lang="ts">
	import Icon from '#lib/components/Icon.svelte';
	import MenuList from '#lib/components/MenuList.svelte';
	import type { MenuProduct } from '#lib/menu.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>Menu · Tapp</title>
</svelte:head>

<h1>Menu</h1>
<p class="muted">max. 10 stuks per keer</p>

<MenuList menu={data.menu} allow18={data.user.is18Plus}>
	{#snippet action(product: MenuProduct)}
		<button type="button" class="add" aria-label="{product.name} toevoegen">
			<Icon name="plus" size={20} />
		</button>
	{/snippet}
</MenuList>

<style>
	h1 {
		margin-bottom: 0.25rem;
	}

	p {
		margin: 0 0 1rem;
		font-size: var(--size-small);
	}

	.add {
		display: grid;
		place-items: center;
		width: 2.75rem;
		height: 2.75rem;
		border: 0;
		border-radius: 50%;
		background: var(--color-primary);
		color: var(--color-on-primary);
		cursor: pointer;
	}
</style>
