<script lang="ts">
	import { glassLevels, statusLabels, type OrderStatus } from '#lib/orders.js';
	import StatusGlass from './StatusGlass.svelte';

	let { status }: { status: OrderStatus } = $props();

	const steps = ['New', 'Preparing', 'Served'] as const;
	const current = $derived(steps.findIndex((step) => step === status));
</script>

<ol aria-label="Voortgang">
	{#each steps as step, i (step)}
		<li class:done={i <= current} aria-current={i === current ? 'step' : undefined}>
			<span class="glass">
				<StatusGlass level={glassLevels[step]} height={i === current ? 44 : 36} />
			</span>
			{statusLabels[step]}
		</li>
	{/each}
</ol>

<style>
	ol {
		display: grid;
		grid-template-columns: repeat(3, 1fr);
		margin: 0;
		padding: 0;
		list-style: none;
		color: var(--color-muted);
		font-size: var(--size-label);
		font-weight: 700;
		line-height: 1.2;
		text-align: center;
	}

	li {
		display: grid;
		justify-items: center;
		gap: 0.4375rem;
	}

	.done {
		color: var(--color-text);
	}

	.glass {
		display: grid;
		place-items: center;
		width: 4.25rem;
		height: 3.875rem;
		border-radius: var(--radius-row);
	}

	[aria-current='step'] {
		font-weight: 900;
	}

	[aria-current='step'] .glass {
		background: var(--color-secondary);
	}
</style>
