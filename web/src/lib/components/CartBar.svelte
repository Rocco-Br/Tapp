<script lang="ts">
	import { maxItems } from '#lib/cart.svelte.js';
	import { euro } from '#lib/products.js';

	let {
		count,
		totalCents,
		guest,
		onclick
	}: { count: number; totalCents: number; guest?: string; onclick?: () => void } = $props();
</script>

{#if count > 0}
	<div class="cartbar" class:behalf={guest}>
		{#if count >= maxItems}
			<p class="limit" role="status">Maximaal {maxItems} stuks per bestelling.</p>
		{/if}
		<button type="button" {onclick}>
			<span class="count">{count}</span>
			<span class="label">
				{guest ? `Winkelwagen · ${guest}` : 'Bekijk winkelwagen'}
			</span>
			<span>{euro(totalCents)}</span>
		</button>
	</div>
{/if}

<style>
	.cartbar {
		position: fixed;
		inset: auto 0.75rem calc(var(--tabbar-height) + 0.75rem);
		z-index: 1;
		display: grid;
		gap: 0.5rem;
		justify-items: center;
	}

	.limit {
		margin: 0;
		padding: 0.375rem 0.875rem;
		border-radius: 999px;
		background: var(--color-warn-bg);
		color: var(--color-warn-text);
		font-size: var(--size-label);
		font-weight: 600;
	}

	button {
		display: flex;
		align-items: center;
		gap: 0.75rem;
		width: 100%;
		min-height: 3.5rem;
		padding: 0 1.25rem 0 0.75rem;
		border: 0;
		border-radius: var(--radius);
		background: var(--color-primary);
		color: var(--color-on-primary);
		font-weight: 600;
		cursor: pointer;
	}

	.count {
		display: grid;
		place-items: center;
		width: 2rem;
		height: 2rem;
		border-radius: 50%;
		background: var(--color-on-primary);
		color: var(--color-primary);
		font-size: var(--size-small);
	}

	.label {
		flex: 1;
		min-width: 0;
		overflow-wrap: anywhere;
		text-align: left;
	}

	@media (min-width: 64rem) {
		.cartbar:not(.behalf) {
			display: none;
		}

		.behalf {
			position: sticky;
			inset: auto 0 1.5rem;
			margin-top: 1.5rem;
		}
	}
</style>
