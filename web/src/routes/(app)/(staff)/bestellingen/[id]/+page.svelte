<script lang="ts">
	import { enhance } from '$app/forms';
	import { afterNavigate, invalidateAll } from '$app/navigation';
	import Alert from '#lib/components/Alert.svelte';
	import Button from '#lib/components/Button.svelte';
	import ConfirmDialog from '#lib/components/ConfirmDialog.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import OrderProgress from '#lib/components/OrderProgress.svelte';
	import ProductImage from '#lib/components/ProductImage.svelte';
	import StatusLabel from '#lib/components/StatusLabel.svelte';
	import { isOpen, type OrderStatus } from '#lib/orders.js';
	import { euro } from '#lib/products.js';
	import { getBoard } from '../board.js';
	import OrderTime from '../OrderTime.svelte';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();

	const board = getBoard();
	const order = $derived(board.orders?.find((order) => order.id === data.order.id) ?? data.order);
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

<a class="back" href={back}><Icon name="chevron-left" size={22} />Bestellingen</a>

<article class="detail">
	<header class="on-tint" style:background="var(--color-status-{order.status.toLowerCase()})">
		<div class="title">
			<h2 bind:this={title} tabindex="-1">
				<span class="sr-only">Bestelling </span>#{order.id}
				<span class="name">{order.guestName}</span>
			</h2>
			<a class="close" bind:this={close} href={back} aria-label="Sluiten">
				<Icon name="x" size={22} />
			</a>
		</div>
		<div class="meta">
			<OrderTime {order} />
			{#if isOpen(order)}
				<time datetime={order.createdAt}>
					om {board.time.format(new Date(order.createdAt))}
				</time>
			{/if}
		</div>
		{#if order.status === 'Cancelled'}
			<StatusLabel status={order.status} />
		{:else}
			<OrderProgress status={order.status} />
		{/if}
	</header>
	{#if order.placedByName !== order.guestName}
		<p class="placer muted">
			<Icon name="user" size={20} />Geplaatst door {order.placedByName} namens {order.guestName}
		</p>
	{/if}

	<div>
		<ul>
			{#each order.lines as line, i (i)}
				<li>
					<ProductImage pictureId={line.pictureId} category={line.category} size={62} />
					<div class="product">
						<strong>{line.quantity}× {line.productName}</strong>
						{#if line.optionsText}
							<span class="options muted">{line.optionsText}</span>
						{/if}
					</div>
					<span class="price">{euro(line.unitPriceCents * line.quantity)}</span>
				</li>
			{/each}
		</ul>
		<p class="total">Totaal <span class="price">{euro(order.totalCents)}</span></p>
	</div>

	{#if form?.error}
		<Alert>{form.error}</Alert>
	{/if}

	{#if step || isOpen(order)}
		<section class="actions" aria-labelledby="actions-title">
			<h3 id="actions-title">Volgende stap</h3>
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
							variant="amber"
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
		margin: 0 0 0.875rem -0.375rem;
		font-weight: 800;
		text-decoration: none;
	}

	.detail {
		display: grid;
		gap: 0.875rem;
		overflow-wrap: anywhere;
	}

	header {
		display: grid;
		gap: 0.875rem;
		padding: 1.125rem 1.25rem 1.25rem;
		border-radius: var(--radius-panel);
	}

	.title {
		display: flex;
		align-items: flex-start;
		gap: 0.75rem;
	}

	h2 {
		flex: 1;
		min-width: 0;
		margin: 0;
		font-size: 2rem;
		line-height: 1.1;
	}

	.name {
		font-weight: 700;
	}

	.close {
		display: none;
	}

	.meta {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		gap: 0.625rem;
	}

	.placer {
		display: flex;
		align-items: center;
		gap: 0.5rem;
		margin: 0;
		font-size: var(--size-small);
	}

	.placer > :global(svg) {
		flex: none;
	}

	ul {
		margin: 0;
		padding: 0;
		list-style: none;
	}

	li {
		display: flex;
		align-items: center;
		gap: 0.875rem;
		padding: 0.625rem 0;
		font-size: var(--size-large);
	}

	.product {
		flex: 1;
		min-width: 0;
	}

	strong {
		font-weight: 900;
	}

	.options {
		display: block;
		font-size: var(--size-small);
	}

	.price {
		font-weight: 800;
		font-variant-numeric: tabular-nums;
		white-space: nowrap;
	}

	.total {
		display: flex;
		align-items: baseline;
		justify-content: space-between;
		margin: 0.5rem 0 0;
		padding-top: 0.875rem;
		border-top: 2px solid var(--color-border);
		font-size: 1.125rem;
		font-weight: 800;
	}

	.total .price {
		font-size: 1.5rem;
		font-weight: 900;
	}

	.actions,
	form {
		display: grid;
		gap: 0.625rem;
	}

	h3 {
		margin: 0;
		font-size: var(--size-h4);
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
			flex: none;
			place-items: center;
			width: 2.75rem;
			height: 2.75rem;
			border-radius: 50%;
			background: var(--color-surface);
		}

		.title {
			align-items: center;
		}

		.detail {
			gap: 1rem;
		}

		.hint {
			display: block;
		}
	}
</style>
