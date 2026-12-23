import { error, redirect } from '@sveltejs/kit';
import type { Handle } from '@sveltejs/kit/hooks';
import { expiredUrl } from '#lib/server/api.js';
import type { User } from '#lib/session.js';

const apiUrl = process.env.API_URL ?? 'http://localhost:5105';
const sessionCookie = '.AspNetCore.Identity.Application';

async function proxy(request: Request, url: URL) {
	const headers = new Headers(request.headers);
	headers.delete('host');
	let response: Response;
	try {
		response = await fetch(new URL(url.pathname + url.search, apiUrl), {
			method: request.method,
			headers,
			body: request.body,
			redirect: 'manual',
			// @ts-expect-error duplex is required by Node to stream a request body
			duplex: 'half'
		});
	} catch {
		return new Response(null, { status: 502 });
	}

	// fetch already decompressed the body, so these would be wrong
	const responseHeaders = new Headers(response.headers);
	responseHeaders.delete('content-encoding');
	responseHeaders.delete('content-length');
	return new Response(response.body, { status: response.status, headers: responseHeaders });
}

export const handle: Handle = async ({ event, resolve }) => {
	if (event.url.pathname.startsWith('/api/')) return proxy(event.request, event.url);

	const me = await event.fetch('/api/auth/me');
	event.locals.user = me.ok ? ((await me.json()) as User) : null;

	if (!event.locals.user && event.url.pathname !== '/inloggen') {
		if (me.status !== 401) error(502, 'Tapp is even niet bereikbaar.');
		const expired = event.cookies.get(sessionCookie) !== undefined;
		redirect(303, expired ? expiredUrl : '/inloggen');
	}

	return resolve(event, { preload: ({ type }) => type !== 'asset' });
};
