import { fail } from '@sveltejs/kit';
import { api, field } from '#lib/server/api.js';
import type { Actions } from './$types';

export const actions: Actions = {
	stop: async (event) => {
		const id = field(await event.request.formData(), 'id');
		if (/^\d+$/.test(id)) {
			const response = await api(event, `/api/events/${id}/stop`, { method: 'POST' });
			if (response.ok || response.status === 409) return { message: 'Event gestopt' };
		}
		return fail(400, { error: 'Stoppen lukt nu niet. Probeer het opnieuw.' });
	}
};
