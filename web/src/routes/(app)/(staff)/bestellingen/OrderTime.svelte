<script lang="ts">
	import Badge from '#lib/components/Badge.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import { isOpen, minutesWaiting, waitingText, type Order } from '#lib/orders.js';
	import { getBoard } from './board.js';

	let { order }: { order: Order } = $props();

	const board = getBoard();
	const open = $derived(isOpen(order));
	const minutes = $derived(minutesWaiting(order, board.now));
	const late = $derived(open && minutes >= 10);
</script>

<Badge tone={late ? 'ink' : 'neutral'}>
	<span class="time" class:muted={!late}>
		<Icon name="clock" size={17} />
		<time datetime={order.createdAt}>
			{open ? waitingText(minutes) : `om ${board.time.format(new Date(order.createdAt))}`}
		</time>
	</span>
</Badge>

<style>
	.time {
		display: flex;
		align-items: center;
		gap: 0.3125rem;
		margin-left: -0.1875rem;
		padding: 0.125rem 0;
		font-size: var(--size-label);
	}
</style>
