<script lang="ts">
	import StatusGlass from '#lib/components/StatusGlass.svelte';

	type Event = { id: number; name: string; startedAt: string; endedAt: string | null };

	let { events }: { events: Event[] } = $props();

	const date = new Intl.DateTimeFormat('nl-NL', {
		day: 'numeric',
		month: 'short',
		year: 'numeric',
		hour: '2-digit',
		minute: '2-digit',
		timeZone: 'Europe/Amsterdam'
	});

	function duration(event: Event) {
		const minutes = Math.round(
			(Date.parse(event.endedAt!) - Date.parse(event.startedAt)) / 60000
		);
		const hours = Math.floor(minutes / 60);
		const rest = minutes % 60;
		if (!hours) return `${rest} min`;
		return rest ? `${hours} u ${rest} min` : `${hours} u`;
	}
</script>

<section aria-labelledby="previous-events">
	<h2 id="previous-events">Eerdere events</h2>
	{#if events.length}
		<ul>
			{#each events as event (event.id)}
				<li>
					<StatusGlass level="full" height={34} />
					<span class="event">
						<span class="name">{event.name}</span>
						<time class="muted" datetime={event.startedAt}>
							{date.format(new Date(event.startedAt))}
						</time>
					</span>
					<span class="duration">{duration(event)}</span>
				</li>
			{/each}
		</ul>
	{:else}
		<p class="empty muted">Nog geen eerdere events.</p>
	{/if}
</section>

<style>
	h2 {
		margin: 0;
		font-size: var(--size-h3);
	}

	ul {
		margin: 0.375rem 0 0;
		padding: 0;
		list-style: none;
	}

	li {
		display: flex;
		align-items: center;
		gap: 0.875rem;
		padding: 0.875rem 0.25rem;
		border-bottom: 2px solid var(--color-border);
		font-size: var(--size-small);
	}

	.event {
		flex: 1;
		min-width: 0;
	}

	.name {
		display: block;
		font-size: var(--size-large);
		font-weight: 800;
		overflow-wrap: anywhere;
	}

	.duration {
		font-weight: 700;
		white-space: nowrap;
	}

	.empty {
		margin: 0;
		padding: 2rem 1rem;
		text-align: center;
	}
</style>
