import { error, fail } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api, field, jsonBody, problemErrors } from '#lib/server/api.js';
import type { Actions, PageServerLoad } from './$types';

const messages: Record<string, ['name', string]> = {
	NameRequired: ['name', 'Vul een naam in.'],
	NameTooLong: ['name', 'Gebruik maximaal 100 tekens.']
};

export const load: PageServerLoad = async (event) => {
	const { event: running } = await event.parent();
	const [response, counts] = await Promise.all([
		api(event, '/api/events'),
		running && api(event, `/api/events/${running.id}/order-counts`)
	]);
	if (!response.ok || (counts && !counts.ok))
		error(502, 'Events laden lukt nu niet. Probeer het zo opnieuw.');
	return {
		previous: (await response.json()) as components['schemas']['EventDto'][],
		counts: counts ? ((await counts.json()) as components['schemas']['OrderCountsDto']) : null
	};
};

export const actions: Actions = {
	start: async (event) => {
		const form = await event.request.formData();
		const values = { name: field(form, 'name').trim(), stock: field(form, 'stock') };
		const body: components['schemas']['StartEventRequest'] = {
			name: values.name,
			resetStock: values.stock === 'reset'
		};
		const response = await api(event, '/api/events', jsonBody('POST', body));
		if (response.ok) return { message: 'Event gestart' };
		if (response.status === 409) return fail(409, { error: 'Er loopt al een event.' });
		return fail(400, { values, errors: await problemErrors(response, messages) });
	},
	stop: async (event) => {
		const id = field(await event.request.formData(), 'id');
		if (/^\d+$/.test(id)) {
			const response = await api(event, `/api/events/${id}/stop`, { method: 'POST' });
			if (response.ok || response.status === 409) return { message: 'Event gestopt' };
		}
		return fail(400, { error: 'Stoppen lukt nu niet. Probeer het opnieuw.' });
	}
};
