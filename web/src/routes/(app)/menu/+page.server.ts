import { redirect } from '@sveltejs/kit';
import { loadMenu, placeOrder } from '#lib/server/orders.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	if (event.locals.user!.role !== 'Guest') redirect(303, '/bestellen');
	return { menu: await loadMenu(event) };
};

export const actions: Actions = {
	order: (event) => placeOrder(event, '/mijn-bestellingen')
};
