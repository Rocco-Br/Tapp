import { redirect } from '@sveltejs/kit';
import { loadMenu, placeOrder } from '#lib/server/orders.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	const { guests } = await event.parent();
	const guest = guests.find((guest) => guest.id === event.params.id);
	if (!guest) redirect(303, '/bestellen?gast=verwijderd');
	return { guest, menu: await loadMenu(event) };
};

export const actions: Actions = {
	order: (event) => placeOrder(event, '/bestellingen', event.params.id)
};
