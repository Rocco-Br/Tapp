<script lang="ts">
	import { glassLevels, statusLabels, type OrderStatus } from '#lib/orders.js';
	import Icon from './Icon.svelte';
	import StatusGlass from './StatusGlass.svelte';

	let { status }: { status: OrderStatus } = $props();
</script>

<span class="status" class:cancelled={status === 'Cancelled'}>
	{#if status === 'Cancelled'}
		<Icon name="x" size={20} stroke={2.8} />
	{:else}
		<StatusGlass level={glassLevels[status]} height={26} />
	{/if}
	<span class="word">{statusLabels[status]}</span>
</span>

<style>
	.status {
		display: inline-flex;
		align-items: center;
		gap: 0.5rem;
		font-weight: 800;
		line-height: 1.625rem;
		white-space: nowrap;
	}

	.word {
		align-self: baseline;
	}

	.cancelled {
		color: var(--color-danger);
	}
</style>
