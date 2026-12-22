import { error, redirect } from '@sveltejs/kit';
import type { Order } from '#lib/orders.js';
import { api } from '#lib/server/api.js';
import { homeFor } from '#lib/session.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	if (event.locals.user!.role !== 'Guest') redirect(303, homeFor(event.locals.user!));
	const response = await api(event, '/api/orders');
	if (!response.ok) error(502, 'Bestellingen laden lukt nu niet. Probeer het zo opnieuw.');
	return { orders: response.status === 200 ? ((await response.json()) as Order[]) : null };
};
