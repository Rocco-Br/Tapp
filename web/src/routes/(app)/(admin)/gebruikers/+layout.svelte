<script lang="ts">
	import { page } from '$app/state';
	import Badge from '#lib/components/Badge.svelte';
	import SearchField from '#lib/components/SearchField.svelte';
	import { roleLabels } from '#lib/session.js';
	import type { LayoutProps } from './$types';

	let { data, children }: LayoutProps = $props();

	let query = $state(page.url.searchParams.get('q') ?? '');
	const users = $derived.by(() => {
		const q = query.trim().toLowerCase();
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
	</header>

	<section class="list" aria-label="Gebruikers">
		<form role="search">
			<SearchField label="Zoek gebruiker" name="q" bind:value={query} />
		</form>
		<div class="card">
			{#if users.length}
				<div class="row head" aria-hidden="true">
					<span class="name">Gebruikersnaam</span>
					<span class="role">Rol</span>
					<span class="age">18+</span>
				</div>
				<ul>
					{#each users as user (user.id)}
						<li class="row">
							<span class="avatar" aria-hidden="true">{user.username[0]}</span>
							<span class="name">
								{user.username}{#if user.username === data.user.username}&nbsp;(jij){/if}
							</span>
							<span class="role">{roleLabels[user.role]}</span>
							<span class="age">
								{#if user.is18Plus}
									<Badge>18+</Badge>
								{:else}
									<Badge tone="warn">Onder 18</Badge>
								{/if}
							</span>
						</li>
					{/each}
				</ul>
			{:else}
				<p class="empty muted">
					{query.trim()
						? `Geen resultaten voor '${query.trim()}'`
						: 'Nog geen gebruikers.'}
				</p>
			{/if}
		</div>
	</section>

	<section class="panel">
		{@render children()}
	</section>
</div>

<style>
	header {
		display: flex;
		align-items: flex-start;
		justify-content: space-between;
		gap: 1rem;
	}

	h1 {
		margin: 0;
	}

	header p {
		margin: 0 0 1.5rem;
	}

	.list {
		display: grid;
		gap: 1rem;
	}

	ul {
		margin: 0;
		padding: 0;
		list-style: none;
	}

	.row {
		display: grid;
		grid-template-columns: auto 1fr auto;
		grid-template-areas: 'avatar name age' 'avatar role age';
		align-items: center;
		column-gap: 0.875rem;
		padding: 0.75rem 1rem;
		color: inherit;
		text-decoration: none;
	}

	li + li {
		border-top: 1px solid var(--color-border);
	}

	.head {
		display: none;
	}

	.avatar {
		grid-area: avatar;
		width: 2.25rem;
		height: 2.25rem;
	}

	.name {
		grid-area: name;
		font-weight: 600;
		overflow-wrap: anywhere;
	}

	.role {
		grid-area: role;
		color: var(--color-muted);
		font-size: var(--size-small);
	}

	.age {
		grid-area: age;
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
			grid-template-columns: minmax(0, 17fr) minmax(0, 11fr);
			align-items: start;
			gap: 0 2rem;
		}

		header {
			grid-column: 1 / -1;
		}

		.row {
			grid-template-columns: 7fr 5fr 5fr;
			grid-template-areas: 'name role age';
			min-height: 3.25rem;
			padding: 0 1rem;
		}

		.head {
			display: grid;
			min-height: 2.75rem;
			border-bottom: 1px solid var(--color-border);
			color: var(--color-muted);
			font-size: var(--size-caption);
		}

		.head .name {
			font-weight: 500;
		}

		.head .role {
			color: inherit;
			font-size: inherit;
		}

		.avatar {
			display: none;
		}

		.role {
			font-size: var(--size-body);
		}
	}
</style>
