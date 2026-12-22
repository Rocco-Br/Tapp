<script lang="ts">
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
	<div class="card">
		{#if events.length}
			<div class="row head" aria-hidden="true">
				<span>Naam</span><span>Datum</span><span>Duur</span>
			</div>
			<ul>
				{#each events as event (event.id)}
					<li class="row">
						<span class="name">{event.name}</span>
						<time class="date" datetime={event.startedAt}>
							{date.format(new Date(event.startedAt))}
						</time>
						<span class="duration">{duration(event)}</span>
					</li>
				{/each}
			</ul>
		{:else}
			<p class="empty muted">Nog geen eerdere events.</p>
		{/if}
	</div>
</section>

<style>
	h2 {
		margin: 0 0 0.5rem;
		color: var(--color-muted);
		font-size: var(--size-label);
		font-weight: 700;
	}

	ul {
		margin: 0;
		padding: 0;
		list-style: none;
	}

	.row {
		display: grid;
		grid-template-columns: 1fr auto;
		grid-template-areas: 'name name' 'date duration';
		column-gap: 0.75rem;
		padding: 0.75rem 1rem;
	}

	li + li {
		border-top: 1px solid var(--color-border);
	}

	.head {
		display: none;
	}

	.name {
		grid-area: name;
		font-weight: 600;
		overflow-wrap: anywhere;
	}

	.date,
	.duration {
		color: var(--color-muted);
		font-size: var(--size-small);
	}

	.date {
		grid-area: date;
	}

	.duration {
		grid-area: duration;
	}

	.empty {
		margin: 0;
		padding: 2rem 1rem;
		text-align: center;
	}

	@media (min-width: 64rem) {
		h2 {
			margin-bottom: 1rem;
			color: var(--color-text);
			font-size: var(--size-h3);
		}

		.row {
			grid-template-columns: 9fr 7fr 4fr;
			grid-template-areas: none;
			align-items: center;
			min-height: 3.25rem;
			padding: 0 1rem;
		}

		.row > * {
			grid-area: auto;
		}

		.head {
			display: grid;
			min-height: 2.75rem;
			border-bottom: 1px solid var(--color-border);
			color: var(--color-muted);
			font-size: var(--size-caption);
			font-weight: 500;
		}

		.date,
		.duration {
			font-size: var(--size-body);
		}
	}
</style>
