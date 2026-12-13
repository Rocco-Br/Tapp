import { redirect } from '@sveltejs/kit';
import { homeFor } from '#lib/session.js';
import type { LayoutServerLoad } from './$types';

export const load: LayoutServerLoad = ({ locals }) => {
	if (locals.user!.role !== 'Admin') redirect(303, homeFor(locals.user!));
};
