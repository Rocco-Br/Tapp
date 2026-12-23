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
		<button type="button" {onclick}>
			<span class="count">{count}</span>
			<span class="label">
				{guest ? `Winkelwagen · ${guest}` : 'Bekijk winkelwagen'}
			</span>
			<span>{euro(totalCents)}</span>
		</button>
		{#if count >= maxItems}
			<p role="status">Maximaal {maxItems} stuks per bestelling.</p>
		{/if}
	</div>
{/if}

<style>
	.cartbar {
		position: fixed;
		inset: auto 0 var(--tabbar-height);
		z-index: 1;
		padding: 0.625rem var(--page-side);
		background: var(--color-bg);
	}

	p {
		margin: 0.5rem 0 0;
		font-size: var(--size-label);
		font-weight: 800;
		text-align: center;
	}

	button {
		display: flex;
		align-items: center;
		gap: 0.75rem;
		width: 100%;
		min-height: 3.375rem;
		padding: 0.25rem 1.125rem;
		border: 0;
		border-radius: var(--radius-button);
		background: var(--color-amber);
		font-weight: 800;
		cursor: pointer;
	}

	.count {
		display: grid;
		flex: none;
		place-items: center;
		width: 1.75rem;
		height: 1.75rem;
		border-radius: 50%;
		background: var(--color-primary);
		color: var(--color-on-primary);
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
			inset: auto 0 0;
			margin-top: 1rem;
			padding: 0.625rem 0;
		}
	}
</style>
