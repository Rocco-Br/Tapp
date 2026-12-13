import { redirect } from '@sveltejs/kit';
import { homeFor } from '#lib/session.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = ({ locals }) => {
	redirect(303, homeFor(locals.user!));
};
