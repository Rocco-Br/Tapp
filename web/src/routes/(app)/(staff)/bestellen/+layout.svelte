<script lang="ts">
	import { page } from '$app/state';
	import Badge from '#lib/components/Badge.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import SearchField from '#lib/components/SearchField.svelte';
	import type { LayoutProps } from './$types';

	let { data, children }: LayoutProps = $props();

	let query = $state(page.url.searchParams.get('q') ?? '');
	const guests = $derived.by(() => {
		const q = query.trim().toLowerCase();
		return data.guests.filter((guest) => guest.username.toLowerCase().includes(q));
	});
	const chosen = $derived(page.params.id !== undefined);
</script>

<div class="behalf" class:chosen>
	<section class="guests" aria-labelledby="guests-title">
		<header>
			<h1 id="guests-title">Bestellen namens</h1>
			<p class="muted">Kies eerst de gast, daarna zie je het menu.</p>
		</header>
		{#if data.guests.length}
			<form role="search">
				<SearchField label="Zoek gast" name="q" bind:value={query} />
			</form>
		{/if}
		<div class="card">
			{#if guests.length}
				<ul>
					{#each guests as guest (guest.id)}
						<li>
							<a
								href="/bestellen/{guest.id}"
								aria-current={guest.id === page.params.id ? 'page' : undefined}
							>
								<span class="avatar" aria-hidden="true">{guest.username[0]}</span>
								<span class="name">{guest.username}</span>
								{#if guest.is18Plus}
									<Badge>18+</Badge>
								{:else}
									<Badge tone="warn">Onder 18</Badge>
								{/if}
								<Icon name="chevron-right" />
							</a>
						</li>
					{/each}
				</ul>
			{:else}
				<p class="empty muted">
					{data.guests.length
						? `Geen resultaten voor '${query.trim()}'`
						: 'Er zijn nog geen gasten. Een beheerder maakt ze aan bij Gebruikers.'}
				</p>
			{/if}
		</div>
	</section>

	<div class="order">
		{@render children()}
	</div>
</div>

<style>
	h1 {
		margin-bottom: 0.25rem;
	}

	header p {
		margin: 0;
		font-size: var(--size-small);
	}

	.guests {
		display: grid;
		gap: 1rem;
	}

	ul {
		margin: 0;
		padding: 0;
		list-style: none;
	}

	li + li {
		border-top: 1px solid var(--color-border);
	}

	a {
		display: flex;
		align-items: center;
		gap: 0.875rem;
		min-height: 3.75rem;
		padding: 0.5rem 1rem;
		text-decoration: none;
	}

	a[aria-current='page'] {
		background: var(--color-accent-bg);
		box-shadow: inset 3px 0 var(--color-primary);
	}

	.name {
		flex: 1;
		min-width: 0;
		font-weight: 600;
		overflow-wrap: anywhere;
	}

	a > :global(svg) {
		flex: none;
		color: var(--color-muted);
	}

	.empty {
		margin: 0;
		padding: 2rem 1rem;
		text-align: center;
	}

	@media (max-width: 63.999rem) {
		.chosen .guests,
		.behalf:not(.chosen) .order {
			display: none;
		}
	}

	@media (min-width: 64rem) {
		.behalf {
			display: grid;
			grid-template-columns: 21.25rem minmax(0, 1fr);
			align-items: start;
			gap: 2rem;
		}

		header p,
		a > :global(svg) {
			display: none;
		}
	}
</style>
