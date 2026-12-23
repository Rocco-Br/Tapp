<script lang="ts">
	import { invalidateAll } from '$app/navigation';
	import Alert from '#lib/components/Alert.svelte';
	import Badge from '#lib/components/Badge.svelte';
	import ConfirmDialog from '#lib/components/ConfirmDialog.svelte';
	import StatusGlass from '#lib/components/StatusGlass.svelte';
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
			<section class="running" aria-labelledby="running-event">
				<div class="summary on-tint">
					<div class="text">
						<Badge tone="ink">Loopt</Badge>
						<h2 id="running-event">{data.event.name}</h2>
						<p class="muted">
							Gestart op <time datetime={data.event.startedAt}>
								{started.format(new Date(data.event.startedAt))}
							</time>
							{#if data.counts}
								· {data.counts.total}&nbsp;{data.counts.total === 1
									? 'bestelling'
									: 'bestellingen'}
							{/if}
						</p>
					</div>
					<StatusGlass level="half" height={104} />
				</div>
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
		margin: 0.1875rem 0 0.875rem;
		font-size: var(--size-small);
	}

	.content {
		display: grid;
		gap: 1.125rem;
	}

	.columns {
		display: grid;
		gap: 2rem;
	}

	.running {
		display: grid;
		gap: 1rem;
		padding: 1.5rem 1.375rem;
		border-radius: var(--radius-panel);
		background: var(--color-accent-bg);
	}

	.summary {
		display: flex;
		align-items: flex-end;
		justify-content: space-between;
		gap: 0.75rem;
	}

	.text {
		display: grid;
		justify-items: start;
		gap: 0.375rem;
		min-width: 0;
	}

	h2 {
		margin: 0;
		font-size: 1.875rem;
		line-height: 1.1;
		overflow-wrap: anywhere;
	}

	.text p {
		margin: 0;
	}

	@media (min-width: 64rem) {
		.intro {
			margin-bottom: 1.125rem;
		}

		.columns {
			grid-template-columns: repeat(2, minmax(0, 1fr));
			align-items: start;
		}
	}
</style>
