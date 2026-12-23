<script lang="ts">
	import { page } from '$app/state';
	import { homeFor, type User } from '#lib/session.js';
	import Button from './Button.svelte';

	const user = $derived(page.data.user as User | undefined);
	const missing = $derived(page.status === 404);
	const title = $derived(missing ? 'Niet gevonden' : 'Tapp is even niet bereikbaar');
</script>

<svelte:head>
	<title>{title} · Tapp</title>
</svelte:head>

<section class="on-tint" class:missing>
	<svg viewBox="0 0 230 120" aria-hidden="true">
		<path d="M112 104Q150 84 192 98Q226 108 206 114Q150 122 100 114Z" fill="#ef9f27" />
		<g transform="translate(118 26) rotate(98)">
			<path
				d="M14 0H66L59 72Q58 78 52 78H28Q22 78 21 72Z"
				fill="#ffffff"
				stroke="#111111"
				stroke-width="5"
				stroke-linejoin="round"
			/>
			<path d="M58 4L62 4L56 66L52 70Z" fill="#ef9f27" />
		</g>
		<g fill="#ffffff" stroke="#111111" stroke-width="4">
			<circle cx="150" cy="99" r="8" />
			<circle cx="166" cy="94" r="10" />
			<circle cx="182" cy="101" r="7" />
		</g>
	</svg>
	<h1>{title}</h1>
	<p>{missing ? page.error?.message : 'Probeer het zo opnieuw.'}</p>
	<div class="buttons">
		{#if !missing}
			<Button onclick={() => location.reload()}>Opnieuw proberen</Button>
		{/if}
		{#if user}
			<Button variant={missing ? 'primary' : 'secondary'} href={homeFor(user)}>
				Naar beginscherm
			</Button>
		{/if}
	</div>
</section>

<style>
	section {
		display: flex;
		flex-direction: column;
		align-items: center;
		justify-content: center;
		gap: 1.125rem;
		min-height: calc(100dvh - 3.5rem - var(--tabbar-height) - 1.375rem);
		padding: 2.5rem 1.625rem;
		border-radius: 2rem;
		background: var(--color-tint-beer);
		text-align: center;
	}

	.missing {
		background: var(--color-tint-soda);
	}

	svg {
		width: 14.375rem;
		max-width: 100%;
	}

	h1 {
		margin: 0.875rem 0 0;
		font-size: 2rem;
	}

	p {
		margin: 0;
		font-size: var(--size-large);
	}

	.buttons {
		display: flex;
		flex-wrap: wrap;
		justify-content: center;
		gap: 0.625rem;
	}

	.buttons :global(.button) {
		width: auto;
	}

	@media (min-width: 64rem) {
		section {
			min-height: 35rem;
		}
	}
</style>
