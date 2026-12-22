<script lang="ts">
	import { enhance } from '$app/forms';
	import { afterNavigate, invalidateAll } from '$app/navigation';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import ConfirmDialog from '#lib/components/ConfirmDialog.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import StatusLabel from '#lib/components/StatusLabel.svelte';
	import { isOpen, minutesWaiting, waitingText, type OrderStatus } from '#lib/orders.js';
	import { euro } from '#lib/products.js';
	import { getBoard } from '../board.js';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();

	const board = getBoard();
	const order = $derived(board.orders?.find((order) => order.id === data.order.id) ?? data.order);
	const minutes = $derived(minutesWaiting(order, board.now));
	const back = $derived(`/bestellingen${board.search}`);
	const action = $derived(`?/status${board.search.replace('?', '&')}`);

	const steps: Partial<
		Record<OrderStatus, { next?: [OrderStatus, string]; back?: [OrderStatus, string] }>
	> = {
		New: { next: ['Preparing', 'Start bereiding'] },
		Preparing: { next: ['Served', 'Geserveerd'], back: ['New', 'Terug naar Nieuw'] },
		Served: { back: ['Preparing', 'Terug naar In bereiding'] }
	};
	const step = $derived(steps[order.status]);
	let submitting = $state<string>();

	let title: HTMLElement;
	let close: HTMLElement;
	afterNavigate(() => title.focus());

	function closeOnEscape(event: KeyboardEvent) {
		if (event.key === 'Escape' && !document.querySelector('dialog[open]')) close.click();
	}
</script>

<svelte:window onkeydown={closeOnEscape} />

<svelte:head>
	<title>Bestelling #{order.id} · Tapp</title>
</svelte:head>

<a class="back" href={back}><Icon name="chevron-left" />Bestellingen</a>

<article class="detail">
	<header>
		<h2 bind:this={title} tabindex="-1"><span class="sr-only">Bestelling </span>#{order.id}</h2>
		<StatusLabel status={order.status} />
		<a class="close" bind:this={close} href={back} aria-label="Sluiten"><Icon name="x" /></a>
	</header>
	<p class="meta" class:late={isOpen(order) && minutes >= 10}>
		{order.guestName} ·
		<time datetime={order.createdAt}>{board.time.format(new Date(order.createdAt))}</time>
		{#if isOpen(order)}· {waitingText(minutes)}{/if}
	</p>
	{#if order.placedByName !== order.guestName}
		<p class="placer muted">
			<Icon name="user" size={16} />Geplaatst door {order.placedByName} namens {order.guestName}
		</p>
	{/if}

	<div class="card lines">
		<ul>
			{#each order.lines as line, i (i)}
				<li>
					<span class="product">{line.quantity}× {line.productName}</span>
					<span class="price">{euro(line.unitPriceCents * line.quantity)}</span>
					{#if line.optionsText}<span class="options muted">{line.optionsText}</span>{/if}
				</li>
			{/each}
		</ul>
		<p class="total"><span>Totaal</span><span class="price">{euro(order.totalCents)}</span></p>
	</div>

	{#if form?.error}
		<Alert>{form.error}</Alert>
	{/if}

	{#if step || isOpen(order)}
		<section class="actions" aria-labelledby="actions-title">
			<h3 id="actions-title" class="muted">Volgende stap</h3>
			{#if step}
				<form
					method="POST"
					{action}
					use:enhance={({ submitter }) => {
						submitting = submitter?.getAttribute('value') ?? undefined;
						return async ({ result, update }) => {
							await update({ navigate: false });
							if (result.type === 'failure') await invalidateAll();
							submitting = undefined;
							if (document.activeElement === document.body)
								title?.focus({ preventScroll: true });
						};
					}}
				>
					{#if step.next}
						<Button
							name="status"
							value={step.next[0]}
							loading={submitting === step.next[0]}
						>
							{step.next[1]}
						</Button>
					{/if}
					{#if step.back}
						<Button
							variant="secondary"
							name="status"
							value={step.back[0]}
							loading={submitting === step.back[0]}
						>
							{step.back[1]}
						</Button>
					{/if}
				</form>
			{/if}
			{#if isOpen(order)}
				<ConfirmDialog
					trigger="Annuleer bestelling"
					title="Bestelling #{order.id} annuleren?"
					confirm="Annuleer bestelling"
					{action}
					fields={{ status: 'Cancelled' }}
				>
					Dit kun je niet ongedaan maken. De voorraad gaat niet terug.
				</ConfirmDialog>
				<p class="hint muted">Annuleren vraagt eerst om bevestiging.</p>
			{/if}
		</section>
	{/if}
</article>

<style>
	.back {
		display: inline-flex;
		align-items: center;
		gap: 0.25rem;
		min-height: 2.75rem;
		margin: -0.75rem 0 0.5rem -0.5rem;
		font-weight: 500;
		text-decoration: none;
	}

	.detail {
		display: grid;
		gap: 1rem;
	}

	header {
		display: flex;
		align-items: center;
		gap: 0.75rem;
	}

	h2 {
		margin: 0;
		font-size: var(--size-h1);
	}

	.close {
		display: none;
	}

	.meta,
	.placer {
		margin: 0;
		font-size: var(--size-small);
	}

	.meta {
		margin-top: -0.5rem;
		color: var(--color-muted);
	}

	.late {
		color: var(--color-warn-text);
	}

	.placer {
		display: flex;
		align-items: center;
		gap: 0.5rem;
	}

	.lines {
		padding: 0.5rem 1rem;
	}

	ul {
		margin: 0;
		padding: 0;
		list-style: none;
	}

	li {
		display: grid;
		grid-template-columns: 1fr auto;
		gap: 0.125rem 1rem;
		padding: 0.75rem 0;
	}

	.product,
	.price {
		font-weight: 600;
	}

	.price {
		font-variant-numeric: tabular-nums;
		text-align: right;
	}

	.options {
		font-size: var(--size-small);
	}

	.total {
		display: flex;
		justify-content: space-between;
		margin: 0;
		padding: 0.875rem 0 0.5rem;
		border-top: 1px solid var(--color-border);
		font-weight: 700;
	}

	.actions,
	form {
		display: grid;
		gap: 0.75rem;
	}

	h3 {
		display: none;
		margin: 0;
		font-size: var(--size-label);
	}

	.hint {
		display: none;
		margin: 0;
		font-size: var(--size-caption);
	}

	@media (min-width: 64rem) {
		.back {
			display: none;
		}

		.close {
			display: grid;
			place-items: center;
			width: 2.75rem;
			height: 2.75rem;
			margin: -0.5rem -0.75rem 0 auto;
			color: var(--color-muted);
		}

		.actions {
			margin-top: 1rem;
		}

		h3,
		.hint {
			display: block;
		}
	}
</style>
