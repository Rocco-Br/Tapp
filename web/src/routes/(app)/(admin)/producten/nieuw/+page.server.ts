import { loadStockItems, saveProduct } from '#lib/server/products.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => ({ stockItems: await loadStockItems(event) });

export const actions: Actions = {
	default: (event) => saveProduct(event, 'POST', '/api/products')
};
