import type { Handle } from '@sveltejs/kit/hooks';

const apiUrl = process.env.API_URL ?? 'http://localhost:5105';

export const handle: Handle = async ({ event, resolve }) => {
	if (!event.url.pathname.startsWith('/api/')) return resolve(event);

	const headers = new Headers(event.request.headers);
	headers.delete('host');
	const response = await fetch(new URL(event.url.pathname + event.url.search, apiUrl), {
		method: event.request.method,
		headers,
		body: event.request.body,
		redirect: 'manual',
		// @ts-expect-error duplex is required by Node to stream a request body
		duplex: 'half'
	});

	// fetch already decompressed the body, so these would be wrong
	const responseHeaders = new Headers(response.headers);
	responseHeaders.delete('content-encoding');
	responseHeaders.delete('content-length');
	return new Response(response.body, { status: response.status, headers: responseHeaders });
};
