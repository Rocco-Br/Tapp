import type { components } from '#lib/api/schema.js';

export type Order = components['schemas']['OrderDto'];

export type OrderStatus = components['schemas']['OrderStatus'];

export const statusLabels: Record<OrderStatus, string> = {
	New: 'Nieuw',
	Preparing: 'In bereiding',
	Served: 'Geserveerd',
	Cancelled: 'Geannuleerd'
};
