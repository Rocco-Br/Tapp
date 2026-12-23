<script lang="ts">
	import Button from '#lib/components/Button.svelte';
	import { roleLabels } from '#lib/session.js';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();

	const role = $derived(roleLabels[data.user.role]);
</script>

<svelte:head>
	<title>Account · Tapp</title>
</svelte:head>

<div class="account">
	<h1>Account</h1>
	<section class="profile on-tint">
		<span class="avatar" aria-hidden="true">{data.user.username[0]}</span>
		<div>
			<p class="name">{data.user.username}</p>
			<p class="muted">{role}</p>
		</div>
	</section>
	<dl>
		<div>
			<dt>Rol</dt>
			<dd>{role}</dd>
		</div>
		<div>
			<dt>18+</dt>
			<dd>{data.user.is18Plus ? 'Ja, bevestigd door de beheerder' : 'Nee'}</dd>
		</div>
	</dl>
	<form method="POST" action="/uitloggen">
		<Button variant="danger" icon="logout">Uitloggen</Button>
	</form>
</div>

<style>
	.account {
		display: grid;
		grid-template-columns: minmax(0, 1fr);
		gap: 0.875rem;
		max-width: 35rem;
		margin: 0 auto;
	}

	h1,
	p {
		margin: 0;
	}

	.profile {
		display: flex;
		align-items: center;
		gap: 1.125rem;
		padding: 1.625rem 1.375rem;
		border-radius: var(--radius-panel);
		background: var(--color-tint-beer);
	}

	.profile div {
		min-width: 0;
	}

	.avatar {
		width: 5.25rem;
		height: 5.25rem;
		background: var(--color-amber);
		font-size: 2.1875rem;
	}

	.name {
		font-size: 1.75rem;
		font-weight: 900;
		line-height: 1.15;
		overflow-wrap: anywhere;
	}

	.muted,
	dl {
		font-size: var(--size-large);
	}

	dl {
		margin: 0;
	}

	dl div {
		display: flex;
		justify-content: space-between;
		gap: 1rem;
		padding: 1rem 0.25rem;
	}

	dl div + div {
		border-top: 2px solid var(--color-border);
	}

	dt {
		color: var(--color-muted);
	}

	dd {
		margin: 0;
		font-weight: 800;
		text-align: right;
	}

	@media (min-width: 64rem) {
		.account {
			margin-top: 1.25rem;
		}
	}
</style>
