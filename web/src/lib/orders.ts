import type { components } from '#lib/api/schema.js';

export type Order = components['schemas']['OrderDto'];

export type OrderStatus = components['schemas']['OrderStatus'];

export const statusLabels: Record<OrderStatus, string> = {
	New: 'Nieuw',
	Preparing: 'In bereiding',
	Served: 'Geserveerd',
	Cancelled: 'Geannuleerd'
};

export type GlassLevel = 'empty' | 'half' | 'full';

export const glassLevels = {
	New: 'empty',
	Preparing: 'half',
	Served: 'full'
} as const satisfies Partial<Record<OrderStatus, GlassLevel>>;

export const isOpen = (order: Order) => order.status === 'New' || order.status === 'Preparing';

export const itemsText = (order: Order) =>
	order.lines
		.map(
			(line) =>
				`${line.quantity}× ${line.productName}${line.optionsText ? ` (${line.optionsText})` : ''}`
		)
		.join(', ');

export const minutesWaiting = (order: Order, now: number) =>
	Math.floor((now - Date.parse(order.createdAt)) / 60_000);

export const waitingText = (minutes: number) =>
	minutes < 1 ? 'zojuist' : `${minutes} min geleden`;
