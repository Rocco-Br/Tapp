import { error, fail, redirect } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api } from '#lib/server/api.js';
import { correctItem, missingItem, saveItem } from '#lib/server/stock.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	const [{ items }, response] = await Promise.all([
		event.parent(),
		api(event, `/api/stock/${event.params.id}/log`)
	]);
	const selected = items.find((item) => String(item.id) === event.params.id);
	if (!selected || response.status === 404) error(404, missingItem);
	if (!response.ok) error(502, 'Mutatielog laden lukt nu niet. Probeer het zo opnieuw.');
	return {
		selected,
		log: (await response.json()) as components['schemas']['StockLogEntryDto'][],
		saved: event.url.searchParams.has('opgeslagen')
	};
};

export const actions: Actions = {
	correct: correctItem,
	save: (event) => saveItem(event, 'PUT', `/api/stock/${event.params.id}`),
	delete: async (event) => {
		const response = await api(event, `/api/stock/${event.params.id}`, { method: 'DELETE' });
		if (response.ok || response.status === 404) redirect(303, '/voorraad');
		if (response.status === 409)
			return fail(409, {
				deleteError: 'Kan niet: dit item wordt gebruikt door een product.'
			});
		return fail(400, { deleteError: 'Verwijderen lukt nu niet. Probeer het opnieuw.' });
	}
};
