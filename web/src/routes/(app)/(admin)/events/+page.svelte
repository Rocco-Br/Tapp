<script lang="ts">
	import { invalidateAll } from '$app/navigation';
	import Alert from '#lib/components/Alert.svelte';
	import Badge from '#lib/components/Badge.svelte';
	import ConfirmDialog from '#lib/components/ConfirmDialog.svelte';
	import PreviousEvents from './PreviousEvents.svelte';
	import StartEventForm from './StartEventForm.svelte';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();

	const started = new Intl.DateTimeFormat('nl-NL', {
		day: 'numeric',
		month: 'short',
		hour: '2-digit',
		minute: '2-digit',
		timeZone: 'Europe/Amsterdam'
	});
</script>

<svelte:head>
	<title>Events · Tapp</title>
</svelte:head>

<h1>Events</h1>
<p class="muted intro">Er kan maar één event tegelijk lopen.</p>

<div class="content">
	{#if form?.error}
		<Alert>{form.error}</Alert>
	{:else if form?.message}
		<Alert variant="ok">{form.message}</Alert>
	{/if}
	{#if !data.event}
		<Alert variant="warn">Er loopt nu geen event. Gasten kunnen niet bestellen.</Alert>
	{/if}

	<div class="columns">
		{#if data.event}
			<section class="card running" aria-labelledby="running-event">
				<Badge tone="new">Loopt</Badge>
				<h2 id="running-event">{data.event.name}</h2>
				<p class="muted">
					Gestart op <time datetime={data.event.startedAt}>
						{started.format(new Date(data.event.startedAt))}
					</time>
					{#if data.counts}
						· {data.counts.total}
						{data.counts.total === 1 ? 'bestelling' : 'bestellingen'}
					{/if}
				</p>
				<ConfirmDialog
					trigger="Event stoppen"
					title="{data.event.name} stoppen?"
					confirm="Event stoppen"
					action="?/stop"
					fields={{ id: data.event.id }}
					onopen={() => void invalidateAll()}
				>
					{#if data.counts?.open}
						{data.counts.open === 1
							? 'Er staat nog 1 open bestelling.'
							: `Er staan nog ${data.counts.open} open bestellingen.`}
						Na het stoppen zien gasten en personeel die niet meer.
					{/if}
					Gasten kunnen daarna niet meer bestellen.
				</ConfirmDialog>
			</section>
		{:else}
			<StartEventForm values={form?.values} errors={form?.errors} />
		{/if}
		<PreviousEvents events={data.previous} />
	</div>
</div>

<style>
	h1 {
		margin: 0;
	}

	.intro {
		margin: 0.25rem 0 1.5rem;
		font-size: var(--size-small);
	}

	.content {
		display: grid;
		gap: 1rem;
	}

	.columns {
		display: grid;
		gap: 2rem;
	}

	.running {
		display: grid;
		justify-items: start;
		gap: 0.5rem;
		padding: 1.25rem;
	}

	.running h2 {
		margin: 0.5rem 0 0;
		font-size: var(--size-h2);
		line-height: 1.2;
	}

	.running p {
		margin: 0 0 0.75rem;
		font-size: var(--size-small);
	}

	.running :global(.button) {
		justify-self: stretch;
	}

	@media (min-width: 64rem) {
		.columns {
			grid-template-columns: minmax(0, 13fr) minmax(0, 15fr);
			align-items: start;
		}
	}
</style>
