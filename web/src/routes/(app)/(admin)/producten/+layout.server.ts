import { error } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api } from '#lib/server/api.js';
import type { LayoutServerLoad } from './$types';

export const load: LayoutServerLoad = async (event) => {
	const response = await api(event, '/api/products');
	if (!response.ok) error(502, 'Producten laden lukt nu niet. Probeer het zo opnieuw.');
	const products = (await response.json()) as components['schemas']['ProductDto'][];
	return { products, categories: [...new Set(products.map((product) => product.category))] };
};
