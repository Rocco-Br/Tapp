import { saveProduct } from '#lib/server/products.js';
import type { Actions } from './$types';

export const actions: Actions = {
	default: (event) => saveProduct(event, 'POST', '/api/products')
};
