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
	<section class="card">
		<div class="profile">
			<span class="avatar">{data.user.username[0]}</span>
			<div>
				<p class="name">{data.user.username}</p>
				<p class="muted">{role}</p>
			</div>
		</div>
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
	</section>
	<form method="POST" action="/uitloggen">
		<Button variant="danger" icon="logout">Uitloggen</Button>
	</form>
</div>

<style>
	.account {
		max-width: 30rem;
		margin: 0 auto;
	}

	.card {
		margin-bottom: 1.5rem;
		padding: 0 1rem;
	}

	.profile {
		display: flex;
		align-items: center;
		gap: 1rem;
		padding: 1rem 0;
	}

	.profile p {
		margin: 0;
	}

	.profile .avatar {
		width: 3.5rem;
		height: 3.5rem;
		font-size: var(--size-h2);
	}

	.name {
		font-size: var(--size-h3);
		font-weight: 700;
	}

	.profile .muted {
		font-size: var(--size-small);
	}

	dl {
		margin: 0;
	}

	dl div {
		display: flex;
		justify-content: space-between;
		gap: 1rem;
		padding: 0.875rem 0;
		border-top: 1px solid var(--color-border);
		font-size: var(--size-small);
	}

	dt {
		color: var(--color-muted);
	}

	dd {
		margin: 0;
		font-weight: 600;
		text-align: right;
	}
</style>
