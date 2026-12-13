import type { LayoutServerLoad } from './$types';

export const load: LayoutServerLoad = ({ locals, url }) => {
	// reading url reruns this load, and so the session check in handle, on every navigation
	void url.pathname;
	return { user: locals.user! };
};
