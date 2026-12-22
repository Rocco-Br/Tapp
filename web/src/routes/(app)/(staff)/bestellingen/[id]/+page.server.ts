import { error, fail, redirect } from '@sveltejs/kit';
import { api, field, jsonBody } from '#lib/server/api.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	const { orders } = await event.parent();
	if (!orders) redirect(303, '/bestellingen');
	const order = orders.find((order) => String(order.id) === event.params.id);
	if (!order) error(404, 'Deze bestelling staat niet op het bord.');
	return { order };
};

export const actions: Actions = {
	status: async (event) => {
		const status = field(await event.request.formData(), 'status');
		const response = await api(
			event,
			`/api/orders/${event.params.id}/status`,
			jsonBody('PATCH', { status })
		);
		if (response.status === 409)
			return fail(409, { error: 'Deze stap kan niet meer. De status is al aangepast.' });
		if (!response.ok)
			return fail(400, { error: 'Status wijzigen lukt nu niet. Probeer het opnieuw.' });
	}
};
