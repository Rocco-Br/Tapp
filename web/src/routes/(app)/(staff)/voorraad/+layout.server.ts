import { error } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api } from '#lib/server/api.js';
import type { LayoutServerLoad } from './$types';

export const load: LayoutServerLoad = async (event) => {
	const response = await api(event, '/api/stock');
	if (!response.ok) error(502, 'Voorraad laden lukt nu niet. Probeer het zo opnieuw.');
	return { items: (await response.json()) as components['schemas']['StockItemDto'][] };
};
