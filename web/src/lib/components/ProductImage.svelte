<script lang="ts">
	import { categoryLook } from '#lib/menu.js';
	import Drink from './Drink.svelte';

	let {
		pictureId,
		category,
		size
	}: { pictureId: string | null; category: string | null; size?: number } = $props();

	const look = $derived(categoryLook(category));
	let failedId = $state<string>();
</script>

<span
	class="image"
	class:thumbnail={size}
	style:width={size && `${size}px`}
	style:height={size && `${size}px`}
	style:background={look.tint}
>
	{#if pictureId && pictureId !== failedId}
		<img
			src="/api/pictures/{pictureId}"
			alt=""
			loading="lazy"
			onerror={() => (failedId = pictureId)}
		/>
	{:else}
		<Drink name={look.drink} stroke={size ? 4 : 3} />
	{/if}
</span>

<style>
	.image {
		position: relative;
		display: grid;
		flex: none;
		grid-template-rows: 100%;
		place-items: center;
		width: 100%;
		height: 100%;
		overflow: hidden;
	}

	.thumbnail {
		border-radius: calc(0.5rem + 13%);
	}

	img {
		position: absolute;
		inset: 0;
		width: 100%;
		height: 100%;
		object-fit: cover;
	}

	.image > :global(svg) {
		width: 76%;
		height: 76%;
	}
</style>
