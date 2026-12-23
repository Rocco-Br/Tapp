<script lang="ts">
	import type { Snippet } from 'svelte';
	import Icon from './Icon.svelte';

	let {
		title,
		back,
		backLabel,
		children
	}: { title: string; back: string; backLabel: string; children: Snippet } = $props();
</script>

<a class="back" href={back}><Icon name="chevron-left" size={22} stroke={2.6} />{backLabel}</a>

<section class="panel">
	<h2>{title}</h2>
	{@render children()}
</section>

<style>
	.back {
		display: inline-flex;
		align-items: center;
		gap: 0.25rem;
		min-height: 2.75rem;
		margin: -0.75rem 0 0.5rem -0.375rem;
		font-weight: 800;
		text-decoration: none;
	}

	.panel {
		display: grid;
		gap: 1.25rem;
	}

	h2 {
		margin: 0;
		font-size: var(--size-h1);
		line-height: 1.1;
		letter-spacing: -0.02em;
		overflow-wrap: anywhere;
	}

	.panel > :global(* + section) {
		padding-top: 1.25rem;
		border-top: 2px solid var(--color-border);
	}

	.panel :global(h3) {
		margin: 0 0 1rem;
		font-size: var(--size-h4);
	}

	@media (min-width: 64rem) {
		.back {
			display: none;
		}

		h2 {
			font-size: var(--size-h2);
			line-height: 1.15;
			letter-spacing: normal;
		}
	}
</style>
