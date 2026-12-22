import { error } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api } from '#lib/server/api.js';
import type { LayoutServerLoad } from './$types';

export const load: LayoutServerLoad = async (event) => {
	// reading url reruns this load on every navigation, so a deleted guest leaves the list
	void event.url.pathname;
	const response = await api(event, '/api/guests');
	if (!response.ok) error(502, 'Gasten laden lukt nu niet. Probeer het zo opnieuw.');
	return { guests: (await response.json()) as components['schemas']['GuestDto'][] };
};
