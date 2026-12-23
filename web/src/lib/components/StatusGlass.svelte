<script lang="ts">
	import type { GlassLevel } from '#lib/orders.js';

	let { level, height = 44 }: { level: GlassLevel; height?: number | string } = $props();

	const id = $props.id();
	const outline = 'M14 24H66L59 90Q58 96 52 96H28Q22 96 21 90Z';
</script>

<svg {height} viewBox="0 0 80 100" aria-hidden="true">
	<path d={outline} fill="#ffffff" />
	{#if level !== 'empty'}
		<clipPath {id}><path d={outline} /></clipPath>
		<rect
			y={level === 'half' ? 56 : 24}
			width="80"
			height="80"
			fill="#ef9f27"
			clip-path="url(#{id})"
		/>
	{/if}
	<path d={outline} fill="none" stroke="#111111" stroke-width="6" stroke-linejoin="round" />
	{#if level === 'full'}
		<path
			d="M17 30Q6 28 9 18Q14 8 25 12Q30 0 42 3Q53 3 56 12Q69 9 72 20Q73 30 63 30Z"
			fill="#ffffff"
			stroke="#111111"
			stroke-width="5"
		/>
	{/if}
</svg>

<style>
	svg {
		display: block;
		flex: none;
		overflow: visible;
	}
</style>
