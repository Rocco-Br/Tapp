<script lang="ts">
	import { beforeNavigate, goto } from '$app/navigation';
	import { resolve } from '$app/paths';
	import { page } from '$app/state';
	import { Cart } from '#lib/cart.svelte.js';
	import Alert from '#lib/components/Alert.svelte';
	import Badge from '#lib/components/Badge.svelte';
	import Button from '#lib/components/Button.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import NoEvent from '#lib/components/NoEvent.svelte';
	import SearchField from '#lib/components/SearchField.svelte';
	import Sheet from '#lib/components/Sheet.svelte';
	import type { LayoutProps } from './$types';

	let { data, children }: LayoutProps = $props();

	let query = $state(page.url.searchParams.get('q') ?? '');
	const guests = $derived.by(() => {
		const q = query.trim().toLowerCase();
		return data.guests.filter((guest) => guest.username.toLowerCase().includes(q));
	});
	const chosen = $derived(page.params.id !== undefined);

	let switching = $state(false);
	let from = $state('');
	let to = $state('');
	const otherCarts = (id: string) =>
		data.guests
			.filter((guest) => guest.id !== id)
			.map((guest) => {
				const cart = new Cart(`${data.user.username}:${guest.id}`);
				cart.load();
				return { guest, cart };
			})
			.filter(({ cart }) => cart.count > 0);

	const route = '/(app)/(staff)/bestellen/[id]';
	beforeNavigate((navigation) => {
		const id = navigation.to?.params?.id;
		if (!id || navigation.to?.route.id !== route) return;
		const others = otherCarts(id);
		if (!others.length) return;
		navigation.cancel();
		from = others.map(({ guest }) => guest.username).join(' en ');
		to = id;
		switching = true;
	});

	function switchGuest() {
		for (const { cart } of otherCarts(to)) cart.clear();
		switching = false;
		void goto(resolve(route, { id: to }));
	}
</script>

<svelte:head>
	{#if !data.event}<title>Bestellen · Tapp</title>{/if}
</svelte:head>

{#if data.event}
	<div class="behalf" class:chosen>
		<section class="guests" aria-labelledby="guests-title">
			<header>
				<svelte:element this={chosen ? 'div' : 'h1'} id="guests-title" class="title">
					Bestellen namens
				</svelte:element>
				<p class="muted">Kies eerst de gast, daarna zie je het menu.</p>
			</header>
			{#if page.url.searchParams.get('gast') === 'verwijderd'}
				<Alert>Deze gast bestaat niet meer.</Alert>
			{/if}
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
									<span class="avatar" aria-hidden="true">
										{guest.username[0]}
									</span>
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
{:else}
	<NoEvent
		text={data.user.role === 'Admin'
			? 'Start een event om te kunnen bestellen.'
			: 'Zodra een event loopt, kun je hier bestellen.'}
		link={data.user.role === 'Admin' ? { href: '/events', label: 'Naar Events' } : null}
	/>
{/if}

<Sheet label="Andere gast kiezen" bind:open={switching}>
	<h2>Andere gast kiezen?</h2>
	<p class="muted">De winkelwagen van {from} wordt geleegd.</p>
	<div class="buttons">
		<Button type="button" variant="secondary" onclick={() => (switching = false)}>
			Annuleren
		</Button>
		<Button type="button" variant="danger" onclick={switchGuest}>Legen</Button>
	</div>
</Sheet>

<style>
	.title {
		margin-bottom: 0.25rem;
		font-size: var(--size-h1);
		font-weight: 700;
		line-height: 1.2;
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

	h2 {
		margin: 0 0 0.5rem;
		font-size: var(--size-h3);
	}

	h2 + p {
		margin: 0 0 1.5rem;
		font-size: var(--size-small);
	}

	.buttons {
		display: grid;
		grid-template-columns: 1fr 1fr;
		gap: 0.75rem;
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
