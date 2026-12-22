<script lang="ts">
	import { statusLabels, type OrderStatus } from '#lib/orders.js';
	import Badge from './Badge.svelte';

	let { status }: { status: OrderStatus } = $props();

	const tones = {
		New: 'new',
		Preparing: 'warn',
		Served: 'neutral',
		Cancelled: 'danger'
	} as const;
</script>

<Badge tone={tones[status]}>{statusLabels[status]}</Badge>
