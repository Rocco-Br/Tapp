<script lang="ts">
	import { page } from '$app/state';
	import Badge from '#lib/components/Badge.svelte';
	import Button from '#lib/components/Button.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import SearchField from '#lib/components/SearchField.svelte';
	import { roleLabels } from '#lib/session.js';
	import type { LayoutProps } from './$types';

	let { data, children }: LayoutProps = $props();

	let query = $state(page.url.searchParams.get('q') ?? '');
	const users = $derived.by(() => {
		const q = query.trim().toLowerCase().normalize();
		return data.users.filter((user) => user.username.toLowerCase().includes(q));
	});
	const detail = $derived(page.url.pathname !== '/gebruikers');
</script>

<div class="users" class:detail>
	<header>
		<div>
			<h1>Gebruikers</h1>
			<p class="muted">
				{data.users.length}
				{data.users.length === 1 ? 'gebruiker' : 'gebruikers'}
			</p>
		</div>
		<div class="new">
			<Button href="/gebruikers/nieuw" icon="plus">
				<span class="short">Nieuw</span><span class="long">Nieuwe gebruiker</span>
			</Button>
		</div>
	</header>

	<section class="list" aria-label="Gebruikers">
		<form role="search">
			<SearchField label="Zoek gebruiker" name="q" bind:value={query} />
		</form>
		{#if users.length}
			<ul>
				{#each users as user (user.id)}
					{@const current = user.id === page.params.id}
					<li>
						<a
							class="row"
							class:on-tint={current}
							href="/gebruikers/{user.id}"
							aria-current={current ? 'page' : undefined}
						>
							<span class="avatar" aria-hidden="true">{user.username[0]}</span>
							<span class="user">
								<span class="name">
									{user.username}{#if user.username === data.user.username}&nbsp;(jij){/if}
								</span>
								<span class="role muted">{roleLabels[user.role]}</span>
							</span>
							{#if user.is18Plus}
								<Badge>18+</Badge>
							{:else}
								<Badge tone="danger">Onder 18</Badge>
							{/if}
							<Icon name="chevron-right" size={20} />
						</a>
					</li>
				{/each}
			</ul>
		{:else}
			<p class="empty muted">
				{query.trim() ? `Geen resultaten voor '${query.trim()}'` : 'Nog geen gebruikers.'}
			</p>
		{/if}
	</section>

	<section class="panel">
		{@render children()}
	</section>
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
		gap: 0.875rem;
		min-height: 4.125rem;
		padding: 0.5rem 0.75rem;
		border-radius: var(--radius-row);
		text-decoration: none;
	}

	.row[aria-current='page'] {
		background: var(--color-accent-bg);
	}

	.row[aria-current='page'] .avatar {
		background: var(--color-amber);
	}

	.row > :global(svg) {
		flex: none;
	}

	.user {
		flex: 1;
		min-width: 0;
	}

	.name,
	.role {
		display: block;
	}

	.name {
		font-size: var(--size-large);
		font-weight: 800;
		overflow-wrap: anywhere;
	}

	.role {
		font-size: var(--size-small);
	}

	.empty {
		margin: 0;
		padding: 2rem 1rem;
		text-align: center;
	}

	@media (max-width: 63.999rem) {
		.users:not(.detail) .panel,
		.detail header,
		.detail .list {
			display: none;
		}
	}

	@media (min-width: 64rem) {
		.users {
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
	}
</style>
