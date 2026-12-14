import { error, fail, redirect } from '@sveltejs/kit';
import { api } from '#lib/server/api.js';
import { missingProduct, saveProduct } from '#lib/server/products.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ params, parent, url }) => {
	const { products } = await parent();
	const selected = products.find((product) => String(product.id) === params.id);
	if (!selected) error(404, missingProduct);
	return { selected, saved: url.searchParams.has('opgeslagen') };
};

export const actions: Actions = {
	save: (event) => saveProduct(event, 'PUT', `/api/products/${event.params.id}`),
	delete: async (event) => {
		const response = await api(event, `/api/products/${event.params.id}`, { method: 'DELETE' });
		if (response.ok || response.status === 404) redirect(303, '/producten');
		return fail(400, { deleteError: 'Verwijderen lukt nu niet. Probeer het opnieuw.' });
	}
};
