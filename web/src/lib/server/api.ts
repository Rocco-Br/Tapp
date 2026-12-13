import { redirect, type RequestEvent } from '@sveltejs/kit';

export const expiredUrl = '/inloggen?sessie=verlopen';

export async function api(event: RequestEvent, path: string, init?: RequestInit) {
	const response = await event.fetch(path, init);
	if (response.status === 401) redirect(303, expiredUrl);
	return response;
}
