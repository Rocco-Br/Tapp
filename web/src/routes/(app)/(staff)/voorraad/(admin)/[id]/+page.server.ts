import { error, fail, redirect } from '@sveltejs/kit';
import { api } from '#lib/server/api.js';
import { correctItem, missingItem, saveItem } from '#lib/server/stock.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ params, parent, url }) => {
	const { items } = await parent();
	const selected = items.find((item) => String(item.id) === params.id);
	if (!selected) error(404, missingItem);
	return { selected, saved: url.searchParams.has('opgeslagen') };
};

export const actions: Actions = {
	correct: correctItem,
	save: (event) => saveItem(event, 'PUT', `/api/stock/${event.params.id}`),
	delete: async (event) => {
		const response = await api(event, `/api/stock/${event.params.id}`, { method: 'DELETE' });
		if (response.ok || response.status === 404) redirect(303, '/voorraad');
		return fail(400, { errors: { form: 'Verwijderen lukt nu niet. Probeer het opnieuw.' } });
	}
};
