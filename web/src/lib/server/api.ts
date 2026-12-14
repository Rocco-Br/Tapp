import { redirect, type RequestEvent } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';

export const expiredUrl = '/inloggen?sessie=verlopen';

export async function api(event: RequestEvent, path: string, init?: RequestInit) {
	const response = await event.fetch(path, init);
	if (response.status === 401) redirect(303, expiredUrl);
	return response;
}

export const jsonBody = (method: string, body: unknown): RequestInit => ({
	method,
	headers: { 'content-type': 'application/json' },
	body: JSON.stringify(body)
});

export const field = (form: FormData, name: string) => {
	const value = form.get(name);
	return typeof value === 'string' ? value : '';
};

export async function problemErrors<Field extends string>(
	response: Response,
	messages: Record<string, [Field, string]>
) {
	const errors: Partial<Record<Field | 'form', string>> = {};
	if (response.status === 400) {
		const problem =
			(await response.json()) as components['schemas']['HttpValidationProblemDetails'];
		for (const code of Object.keys(problem.errors ?? {})) {
			const [name, message] = messages[code] ?? [
				'form',
				'Opslaan lukt niet. Controleer de velden.'
			];
			errors[name] ??= message;
		}
	}
	if (Object.keys(errors).length === 0)
		errors.form = 'Opslaan lukt nu niet. Probeer het opnieuw.';
	return errors;
}
