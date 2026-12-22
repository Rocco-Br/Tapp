import { redirect } from '@sveltejs/kit';
import { loadOrders } from '#lib/server/orders.js';
import { homeFor } from '#lib/session.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	if (event.locals.user!.role !== 'Guest') redirect(303, homeFor(event.locals.user!));
	return { orders: await loadOrders(event) };
};
