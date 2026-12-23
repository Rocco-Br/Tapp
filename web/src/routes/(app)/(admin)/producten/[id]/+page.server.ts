import { error, fail, redirect } from '@sveltejs/kit';
import { api } from '#lib/server/api.js';
import { loadStockItems, missingProduct } from '#lib/server/products.js';
import { pictureError } from '../picture.js';
import { saveWithPicture } from '../saveWithPicture.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	const [{ products }, stockItems] = await Promise.all([event.parent(), loadStockItems(event)]);
	const selected = products.find((product) => String(product.id) === event.params.id);
	if (!selected) error(404, missingProduct);
	const pictureCode = event.url.searchParams.get('foto');
	return {
		selected,
		stockItems,
		saved: event.url.searchParams.has('opgeslagen'),
		pictureError: pictureCode === null ? undefined : pictureError(pictureCode)
	};
};

export const actions: Actions = {
	save: (event) => saveWithPicture(event, 'PUT', `/api/products/${event.params.id}`),
	delete: async (event) => {
		const response = await api(event, `/api/products/${event.params.id}`, { method: 'DELETE' });
		if (response.ok || response.status === 404) redirect(303, '/producten');
		return fail(400, { deleteError: 'Verwijderen lukt nu niet. Probeer het opnieuw.' });
	}
};
