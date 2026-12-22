<script lang="ts">
	import { statusLabels, type OrderStatus } from '#lib/orders.js';
	import Icon from './Icon.svelte';

	let { status }: { status: OrderStatus } = $props();

	const steps: OrderStatus[] = ['New', 'Preparing', 'Served'];
	const current = $derived(steps.indexOf(status));
</script>

<ol class="progress at-{current}" aria-label="Voortgang">
	{#each steps as step, i (step)}
		<li class:done={i <= current} aria-current={i === current ? 'step' : undefined}>
			<span class="dot">
				{#if i <= current}<Icon name="tick" size={12} />{/if}
			</span>
			{statusLabels[step]}
		</li>
	{/each}
</ol>

<style>
	.progress {
		position: relative;
		display: grid;
		grid-template-columns: 1fr auto 1fr;
		margin: 0;
		padding: 0;
		list-style: none;
		font-size: var(--size-caption);
		color: var(--color-muted);
	}

	.progress::before,
	.progress::after {
		content: '';
		position: absolute;
		top: calc(0.5rem - 1.5px);
		left: 0.5rem;
		height: 3px;
		background: var(--color-border);
	}

	.progress::before {
		right: 0.5rem;
	}

	.progress::after {
		width: 0;
		background: var(--color-text);
	}

	.at-1::after {
		width: calc(50% - 0.5rem);
	}

	.at-2::after {
		width: calc(100% - 1rem);
	}

	li {
		position: relative;
		z-index: 1;
		display: grid;
		justify-items: center;
		gap: 0.5rem;
	}

	li:first-child {
		justify-items: start;
	}

	li:last-child {
		justify-items: end;
	}

	.dot {
		display: grid;
		place-items: center;
		width: 1rem;
		height: 1rem;
		border: 2px solid var(--color-border);
		border-radius: 50%;
		background: var(--color-surface);
	}

	.done {
		color: var(--color-text);
	}

	.done .dot {
		border-color: var(--color-text);
		background: var(--color-text);
		color: var(--color-surface);
	}

	[aria-current='step'] {
		font-weight: 600;
	}
</style>
