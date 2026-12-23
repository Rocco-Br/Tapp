import { loadStockItems } from '#lib/server/products.js';
import { saveWithPicture } from '../saveWithPicture.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => ({ stockItems: await loadStockItems(event) });

export const actions: Actions = {
	default: (event) => saveWithPicture(event, 'POST', '/api/products')
};
