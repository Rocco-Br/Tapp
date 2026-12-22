import { error } from '@sveltejs/kit';
import { loadMenu, placeOrder } from '#lib/server/orders.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	const { guests } = await event.parent();
	const guest = guests.find((guest) => guest.id === event.params.id);
	if (!guest) error(404, 'Deze gast bestaat niet.');
	return { guest, menu: await loadMenu(event) };
};

export const actions: Actions = {
	order: (event) => placeOrder(event, '/bestellingen', event.params.id)
};
