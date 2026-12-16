import { error, fail, redirect } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api, field, jsonBody } from '#lib/server/api.js';
import type { MenuCategory } from '#lib/menu.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	const response = await api(event, '/api/menu');
	if (!response.ok) error(502, 'Menu laden lukt nu niet. Probeer het zo opnieuw.');
	return { menu: (await response.json()) as MenuCategory[] };
};

const unavailable = 'Een product is niet meer beschikbaar. Pas je wagen aan.';

export const actions: Actions = {
	order: async (event) => {
		let lines: unknown;
		try {
			lines = JSON.parse(field(await event.request.formData(), 'lines'));
		} catch {
			lines = [];
		}
		const response = await api(event, '/api/orders', jsonBody('POST', { lines }));
		if (response.status === 201) {
			const order = (await response.json()) as components['schemas']['PlacedOrderDto'];
			redirect(303, `/mijn-bestellingen?geplaatst=${order.id}`);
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
};
