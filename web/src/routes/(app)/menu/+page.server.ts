import { error } from '@sveltejs/kit';
import { api } from '#lib/server/api.js';
import type { MenuCategory } from '#lib/menu.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	const response = await api(event, '/api/menu');
	if (!response.ok) error(502, 'Menu laden lukt nu niet. Probeer het zo opnieuw.');
	return { menu: (await response.json()) as MenuCategory[] };
};
