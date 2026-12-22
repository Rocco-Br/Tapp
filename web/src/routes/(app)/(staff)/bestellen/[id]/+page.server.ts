import { error } from '@sveltejs/kit';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	const { guests } = await event.parent();
	const guest = guests.find((guest) => guest.id === event.params.id);
	if (!guest) error(404, 'Deze gast bestaat niet.');
	return { guest };
};
