import { isRedirect, redirect, type RequestEvent } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api } from '#lib/server/api.js';
import { saveProduct } from '#lib/server/products.js';

export async function saveWithPicture(event: RequestEvent, method: 'POST' | 'PUT', path: string) {
	const picture = (await event.request.clone().formData()).get('picture');
	try {
		return await saveProduct(event, method, path);
	} catch (saved) {
		const id = isRedirect(saved) && /^\/producten\/(\d+)\?/.exec(saved.location)?.[1];
		if (!id || !(picture instanceof File) || !picture.size) throw saved;

		const response = await api(event, `/api/products/${id}/picture`, {
			method: 'PUT',
			body: picture
		});
		if (response.ok) throw saved;
		const problem = (
			response.status === 400 ? await response.json() : {}
		) as components['schemas']['HttpValidationProblemDetails'];
		const [code = 'mislukt'] = Object.keys(problem.errors ?? {});
		redirect(303, `/producten/${id}?opgeslagen&foto=${code}`);
	}
}
