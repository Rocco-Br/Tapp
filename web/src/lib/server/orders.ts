import { error, type RequestEvent } from '@sveltejs/kit';
import type { Order } from '#lib/orders.js';
import { api } from './api.js';

export async function loadOrders(event: RequestEvent) {
	const response = await api(event, '/api/orders');
	if (!response.ok) error(502, 'Bestellingen laden lukt nu niet. Probeer het zo opnieuw.');
	return response.status === 200 ? ((await response.json()) as Order[]) : null;
}
