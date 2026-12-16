<script lang="ts">
	import TabBar from '#lib/components/TabBar.svelte';
	import TopBar from '#lib/components/TopBar.svelte';
	import { navFor } from '#lib/session.js';
	import type { LayoutProps } from './$types';

	let { data, children }: LayoutProps = $props();

	const nav = $derived(navFor(data.user));
</script>

<TopBar user={data.user} items={nav.top} event={data.event} />
<main>
	{@render children()}
</main>
<TabBar items={nav.tabs} />

<style>
	main {
		max-width: 72rem;
		margin: 0 auto;
		padding: 1.5rem 1rem calc(var(--tabbar-height) + 1.5rem);
	}

	@media (min-width: 64rem) {
		main {
			padding: 3rem 2rem;
		}
	}
</style>
