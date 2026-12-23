<script lang="ts">
	import { page } from '$app/state';
	import Badge from '#lib/components/Badge.svelte';
	import Button from '#lib/components/Button.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import SearchField from '#lib/components/SearchField.svelte';
	import { stockLabel } from '#lib/stock.js';
	import type { LayoutProps } from './$types';

	let { data, children }: LayoutProps = $props();

	let query = $state(page.url.searchParams.get('q') ?? '');
	const items = $derived.by(() => {
		const q = query.trim().toLowerCase();
		return data.items.filter((item) => item.name.toLowerCase().includes(q));
	});
	const admin = $derived(data.user.role === 'Admin');
	const detail = $derived(page.url.pathname !== '/voorraad');
	const count = (label: string) => data.items.filter((item) => stockLabel(item) === label).length;
	const summary = $derived(
		[
			`${data.items.length} ${data.items.length === 1 ? 'voorraaditem' : 'voorraaditems'}`,
			count('Op') && `${count('Op')} op`,
			count('Bijna op') && `${count('Bijna op')} bijna op`
		]
			.filter(Boolean)
			.join(' · ')
	);
</script>

<div class="stock" class:admin class:detail>
	<header>
		<div>
			<h1>Voorraad</h1>
			<p class="muted">{summary}</p>
		</div>
		{#if admin}
			<div class="new">
				<Button href="/voorraad/nieuw" icon="plus">
					<span class="short">Nieuw</span><span class="long">Nieuw voorraaditem</span>
				</Button>
			</div>
		{/if}
	</header>

	<section class="list" aria-label="Voorraad">
		<form role="search">
			<SearchField label="Zoek voorraaditem" name="q" bind:value={query} />
		</form>
		{#if items.length}
			<ul>
				{#each items as item (item.id)}
					{@const label = stockLabel(item)}
					{@const current = String(item.id) === page.params.id}
					{#snippet cells()}
						<span class="name">
							<strong>{item.name}</strong>
							<span class="unit muted">{item.unit}</span>
						</span>
						{#if label}<Badge tone="danger">{label}</Badge>{/if}
						<span class="quantity" class:low={label}>
							{item.quantity.toLocaleString('nl-NL')}
						</span>
					{/snippet}
					<li>
						{#if admin}
							<a
								class="row"
								class:on-tint={current}
								href="/voorraad/{item.id}"
								aria-current={current ? 'page' : undefined}
							>
								{@render cells()}
								<Icon name="chevron-right" size={20} />
							</a>
						{:else}
							<div class="row">{@render cells()}</div>
						{/if}
					</li>
				{/each}
			</ul>
		{:else}
			<p class="empty muted">
				{query.trim()
					? `Geen resultaten voor '${query.trim()}'`
					: 'Nog geen voorraaditems.'}
			</p>
		{/if}
	</section>

	{#if admin}
		<section class="panel">
			{@render children()}
		</section>
	{:else}
		{@render children()}
	{/if}
</div>

<style>
	header {
		display: flex;
		align-items: center;
		justify-content: space-between;
		gap: 0.75rem;
		margin-bottom: 0.875rem;
	}

	h1 {
		margin: 0;
	}

	header p {
		margin: 0.1875rem 0 0;
		font-size: var(--size-small);
	}

	.new {
		flex: none;
	}

	.new :global(.button) {
		min-height: 3.125rem;
		padding: 0.25rem 1.125rem 0.25rem 0.875rem;
		font-size: var(--size-body);
	}

	.long {
		display: none;
	}

	.list {
		display: grid;
		gap: 0.875rem;
	}

	ul {
		display: grid;
		gap: 0.125rem;
		margin: 0;
		padding: 0;
		list-style: none;
	}

	.row {
		display: flex;
		align-items: center;
		gap: 0.75rem;
		min-height: 3.75rem;
		padding: 0.5rem 0.875rem;
		border-radius: var(--radius-row);
		text-decoration: none;
	}

	.row[aria-current='page'] {
		background: var(--color-accent-bg);
	}

	.row > :global(svg) {
		flex: none;
	}

	.name {
		flex: 1;
		min-width: 0;
		font-size: var(--size-large);
		overflow-wrap: anywhere;
	}

	strong {
		font-weight: 800;
	}

	.unit {
		font-size: var(--size-small);
	}

	.quantity {
		min-width: 1.875rem;
		font-size: var(--size-h4);
		font-weight: 900;
		font-variant-numeric: tabular-nums;
		text-align: right;
	}

	.low {
		color: var(--color-danger);
	}

	.empty {
		margin: 0;
		padding: 2rem 1rem;
		text-align: center;
	}

	@media (max-width: 63.999rem) {
		.stock:not(.detail) .panel,
		.detail header,
		.detail .list {
			display: none;
		}
	}

	@media (min-width: 64rem) {
		.admin {
			display: grid;
			grid-template-columns: repeat(2, minmax(0, 1fr));
			align-items: start;
			gap: 0 2rem;
		}

		header {
			grid-column: 1 / -1;
			margin-bottom: 1.125rem;
		}

		.new :global(.button) {
			padding: 0.25rem 1.25rem;
		}

		.short {
			display: none;
		}

		.long {
			display: inline;
		}

		.stock:not(.admin) .list {
			max-width: 45rem;
		}
	}
</style>
