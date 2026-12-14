<script lang="ts">
	type Entry = { id: number; delta: number; reason: string; user: string; at: string };

	let { entries }: { entries: Entry[] } = $props();

	const when = new Intl.DateTimeFormat('nl-NL', {
		day: 'numeric',
		month: 'short',
		hour: '2-digit',
		minute: '2-digit',
		timeZone: 'Europe/Amsterdam'
	});
</script>

{#if entries.length}
	<ul>
		{#each entries as entry (entry.id)}
			<li>
				<strong class:minus={entry.delta < 0}>
					{entry.delta < 0 ? '−' : '+'}{Math.abs(entry.delta).toLocaleString('nl-NL')}
				</strong>
				<span class="reason">{entry.reason}</span>
				<span class="meta">
					{entry.user} ·
					<time datetime={entry.at}>{when.format(new Date(entry.at))}</time>
				</span>
			</li>
		{/each}
	</ul>
{:else}
	<p class="muted">Nog geen mutaties.</p>
{/if}

<style>
	ul {
		display: grid;
		gap: 0.5rem;
		margin: 0;
		padding: 0;
		list-style: none;
	}

	li {
		display: grid;
		grid-template-columns: 3.5rem 1fr;
		grid-template-areas: 'delta reason' 'delta meta';
		align-items: center;
		column-gap: 0.5rem;
		padding: 0.625rem 1rem;
		border-radius: var(--radius);
		background: var(--color-sunken);
	}

	strong {
		grid-area: delta;
		font-variant-numeric: tabular-nums;
	}

	.minus {
		color: var(--color-danger);
	}

	.reason {
		grid-area: reason;
		font-weight: 600;
		overflow-wrap: anywhere;
	}

	.meta {
		grid-area: meta;
		color: var(--color-muted);
		font-size: var(--size-caption);
	}

	p {
		margin: 0;
		font-size: var(--size-small);
	}
</style>
