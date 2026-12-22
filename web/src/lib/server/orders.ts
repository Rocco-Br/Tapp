import { error, fail, redirect, type RequestEvent } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import type { MenuCategory } from '#lib/menu.js';
import type { Order } from '#lib/orders.js';
import { api, field, jsonBody } from './api.js';

export async function loadOrders(event: RequestEvent) {
	const response = await api(event, '/api/orders');
	if (!response.ok) error(502, 'Bestellingen laden lukt nu niet. Probeer het zo opnieuw.');
	return response.status === 200 ? ((await response.json()) as Order[]) : null;
}

export async function loadMenu(event: RequestEvent) {
	const response = await api(event, '/api/menu');
	if (!response.ok) error(502, 'Menu laden lukt nu niet. Probeer het zo opnieuw.');
	return (await response.json()) as MenuCategory[];
}

const unavailable = 'Een product is niet meer beschikbaar. Pas je wagen aan.';

export async function placeOrder(event: RequestEvent, board: string, guestId?: string) {
	const form = await event.request.formData();
	const key = field(form, 'key') || undefined;
	let lines: unknown;
	try {
		lines = JSON.parse(field(form, 'lines'));
	} catch {
		lines = [];
	}
	const response = await api(event, '/api/orders', jsonBody('POST', { lines, guestId, key }));
	if (response.status === 201) {
		const order = (await response.json()) as components['schemas']['PlacedOrderDto'];
		redirect(303, `${board}?geplaatst=${order.id}`);
	}
	if (response.status === 400) {
		const problem = (await response
			.json()
			.catch(() => ({}))) as components['schemas']['HttpValidationProblemDetails'];
		const tooMany = Object.keys(problem.errors ?? {}).includes('ItemCount');
		return fail(400, {
			error: tooMany ? 'Maximaal 10 stuks per bestelling.' : unavailable
		});
	}
	if (response.status === 403)
		return fail(403, { error: 'Deze bestelling bevat 18+-producten.' });
	if (response.status === 409) return fail(409, { error: 'Er loopt nu geen event.' });
	if (response.status === 429)
		return fail(429, { error: 'Even rustig aan, probeer het zo opnieuw.' });
	return fail(502, { error: 'Bestellen lukt nu niet. Probeer het opnieuw.' });
}
