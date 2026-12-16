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

<a class="back" href={back}><Icon name="chevron-left" />{backLabel}</a>

<section class="card">
	<h2>{title}</h2>
	{@render children()}
</section>

<style>
	.back {
		display: inline-flex;
		align-items: center;
		gap: 0.25rem;
		min-height: 2.75rem;
		margin: -0.75rem 0 0.5rem -0.5rem;
		font-weight: 500;
		text-decoration: none;
	}

	.card {
		display: grid;
		gap: 1.5rem;
		border: 0;
	}

	h2 {
		margin: 0;
		font-size: var(--size-h1);
		line-height: 1.2;
	}

	.card > :global(* + section) {
		padding-top: 1.5rem;
		border-top: 1px solid var(--color-border);
	}

	.card :global(h3) {
		margin: 0 0 1rem;
		font-size: var(--size-body);
	}

	@media (min-width: 64rem) {
		.back {
			display: none;
		}

		.card {
			padding: 1.5rem;
			border: 1px solid var(--color-border);
		}

		h2 {
			font-size: var(--size-h3);
		}
	}
</style>
