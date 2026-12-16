import { error } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api } from '#lib/server/api.js';
import type { LayoutServerLoad } from './$types';

export const load: LayoutServerLoad = async (event) => {
	// reading url reruns this load, and so the session check in handle, on every navigation
	void event.url.pathname;
	const response = await api(event, '/api/events/current');
	if (!response.ok) error(502, 'Event laden lukt nu niet. Probeer het zo opnieuw.');
	return {
		user: event.locals.user!,
		event:
			response.status === 200
				? ((await response.json()) as components['schemas']['EventDto'])
				: null
	};
};
