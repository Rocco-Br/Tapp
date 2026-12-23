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
				<strong>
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
		margin: 0;
		padding: 0;
		list-style: none;
	}

	li {
		display: flex;
		flex-wrap: wrap;
		align-items: baseline;
		gap: 0 0.75rem;
		padding: 0.625rem 0;
		border-top: 2px solid var(--color-border);
	}

	strong {
		min-width: 2.5rem;
		font-weight: 900;
		font-variant-numeric: tabular-nums;
	}

	.reason {
		flex: 1 1 8rem;
		overflow-wrap: anywhere;
	}

	.meta {
		margin-left: auto;
		color: var(--color-muted);
		font-size: var(--size-label);
		overflow-wrap: anywhere;
		text-align: right;
	}

	p {
		margin: 0;
		font-size: var(--size-small);
	}
</style>
