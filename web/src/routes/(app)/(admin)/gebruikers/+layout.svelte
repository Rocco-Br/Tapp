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
		<div class="card">
			{#if users.length}
				<div class="row head" aria-hidden="true">
					<span class="name">Gebruikersnaam</span>
					<span class="role">Rol</span>
					<span class="age">18+</span>
				</div>
				<ul>
					{#each users as user (user.id)}
						<li>
							<a
								class="row"
								href="/gebruikers/{user.id}"
								aria-current={user.id === page.params.id ? 'page' : undefined}
							>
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
								<Icon name="chevron-right" />
							</a>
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
		grid-template-columns: auto 1fr auto auto;
		grid-template-areas: 'avatar name age chevron' 'avatar role age chevron';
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

	.row > :global(svg) {
		grid-area: chevron;
		color: var(--color-muted);
	}

	.row[aria-current='page'] {
		background: var(--color-accent-bg);
		box-shadow: inset 3px 0 var(--color-primary);
	}

	.new {
		position: fixed;
		right: 1rem;
		bottom: calc(var(--tabbar-height) + 1rem);
		z-index: 1;
	}

	.long {
		display: none;
	}

	.empty {
		margin: 0;
		padding: 2rem 1rem;
		text-align: center;
	}

	@media (max-width: 63.999rem) {
		.list {
			padding-bottom: 4.5rem;
		}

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

		.new {
			position: static;
		}

		.short {
			display: none;
		}

		.long {
			display: inline;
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

		.avatar,
		.row > :global(svg) {
			display: none;
		}

		.role {
			font-size: var(--size-body);
		}
	}
</style>
