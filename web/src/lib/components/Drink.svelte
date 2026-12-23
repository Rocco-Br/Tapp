<script lang="ts">
	import type { DrinkName } from '#lib/menu.js';

	let {
		name,
		height = 96,
		stroke = 3
	}: { name: DrinkName; height?: number | string; stroke?: number } = $props();

	const id = $props.id();

	const tumbler = 'M14 24H66L59 90Q58 96 52 96H28Q22 96 21 90Z';
	const shapes: Record<
		DrinkName,
		{ outline: string; lines?: string; liquid?: { top: number; color: string } }
	> = {
		beer: { outline: tumbler, liquid: { top: 24, color: '#ef9f27' } },
		tulip: {
			outline: 'M20 22Q12 56 34 66H46Q68 56 60 22Z',
			lines: 'M40 66V90M24 95H56',
			liquid: { top: 22, color: '#b4541a' }
		},
		wine: {
			outline: 'M20 14Q14 58 40 60Q66 58 60 14Z',
			lines: 'M40 60V92M24 95H56',
			liquid: { top: 30, color: '#8e1f3b' }
		},
		soda: {
			outline: 'M17 16H63L57 90Q56.5 96 51 96H29Q23.5 96 23 90Z',
			lines: 'M46 34L56 2',
			liquid: { top: 28, color: '#54260f' }
		},
		coffee: {
			outline: 'M10 40H58L55 74Q54 86 43 86H25Q14 86 13 74Z',
			lines: 'M57 48H62Q73 48 73 58T62 69H56M14 95H54M25 30Q19 24 25 18T25 6M43 30Q37 24 43 18T43 6',
			liquid: { top: 50, color: '#54260f' }
		},
		snack: {
			outline: 'M8 58H72Q71 84 54 94H26Q9 84 8 58Z',
			lines: 'M44 34L54 8'
		},
		glass: { outline: tumbler }
	};
	const shape = $derived(shapes[name]);
</script>

<svg {height} viewBox="0 0 80 100" aria-hidden="true">
	{#if name === 'snack'}
		<g fill="#b4541a" stroke="#111111" stroke-width={stroke}>
			<circle cx="23" cy="50" r="12" />
			<circle cx="57" cy="50" r="12" />
			<circle cx="40" cy="44" r="14" />
		</g>
	{/if}
	<path d={shape.outline} fill="#ffffff" />
	{#if shape.liquid}
		<clipPath {id}><path d={shape.outline} /></clipPath>
		<g clip-path="url(#{id})">
			<rect y={shape.liquid.top} width="80" height="80" fill={shape.liquid.color} />
			{#if name === 'beer'}
				<g fill="#fac775">
					<circle cx="32" cy="62" r="3" />
					<circle cx="46" cy="76" r="2.5" />
					<circle cx="44" cy="50" r="2" />
				</g>
			{:else if name === 'tulip'}
				<g fill="#e08b4a">
					<circle cx="34" cy="46" r="2.5" />
					<circle cx="46" cy="54" r="2" />
				</g>
			{:else if name === 'soda'}
				<g fill="#c98f6b">
					<rect
						x="28"
						y="32"
						width="14"
						height="14"
						rx="3"
						transform="rotate(-12 35 39)"
					/>
					<rect
						x="42"
						y="44"
						width="13"
						height="13"
						rx="3"
						transform="rotate(14 48 50)"
					/>
				</g>
			{:else if name === 'coffee'}
				<rect y="50" width="80" height="6" fill="#c98f6b" />
			{/if}
		</g>
	{/if}
	<g
		fill="none"
		stroke="#111111"
		stroke-width={stroke}
		stroke-linecap="round"
		stroke-linejoin="round"
	>
		<path d={shape.lines} />
		<path d={shape.outline} />
	</g>
	{#if name === 'beer' || name === 'tulip'}
		<g
			fill="#ffffff"
			transform={name === 'beer'
				? 'translate(40 22) scale(1.12)'
				: 'translate(40 20) scale(0.9)'}
		>
			<circle cx="-14" r="9" />
			<circle cy="-5" r="11" />
			<circle cx="14" r="9" />
			<rect x="-23" width="46" height="9" rx="4" />
			<rect x="-20" y="2" width="7" height="20" rx="3.5" />
		</g>
	{/if}
</svg>

<style>
	svg {
		display: block;
		flex: none;
		overflow: visible;
	}
</style>
