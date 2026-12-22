import { error, fail, redirect } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api, field, jsonBody } from '#lib/server/api.js';
import { userErrors } from '#lib/server/users.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ params, parent, locals, url }) => {
	const { users } = await parent();
	const selected = users.find((user) => user.id === params.id);
	if (!selected) error(404, 'Deze gebruiker bestaat niet.');
	return {
		selected,
		self: selected.username === locals.user!.username,
		saved: url.searchParams.has('opgeslagen')
	};
};

export const actions: Actions = {
	save: async (event) => {
		const form = await event.request.formData();
		const body: components['schemas']['UpdateUserRequest'] = {
			username: field(form, 'username').trim(),
			role: field(form, 'role'),
			is18Plus: form.has('is18Plus')
		};
		const response = await api(event, `/api/users/${event.params.id}`, jsonBody('PUT', body));
		if (response.ok) redirect(303, `/gebruikers/${event.params.id}?opgeslagen`);
		if (response.status === 404) error(404, 'Deze gebruiker bestaat niet.');
		return fail(400, { values: body, errors: await userErrors(response, body) });
	},
	password: async (event) => {
		const form = await event.request.formData();
		const body: components['schemas']['SetPasswordRequest'] = {
			password: field(form, 'password')
		};
		const response = await api(
			event,
			`/api/users/${event.params.id}/password`,
			jsonBody('POST', body)
		);
		if (response.ok) return { passwordSet: true };
		if (response.status === 404) error(404, 'Deze gebruiker bestaat niet.');
		const errors = await userErrors(response, body);
		return fail(400, { errors: { password: errors.password ?? errors.form } });
	},
	delete: async (event) => {
		const response = await api(event, `/api/users/${event.params.id}`, { method: 'DELETE' });
		if (response.ok || response.status === 404) redirect(303, '/gebruikers');
		if (response.status === 400) {
			const problem =
				(await response.json()) as components['schemas']['HttpValidationProblemDetails'];
			if (problem.errors?.HasOrders) return fail(400, { hasOrders: true });
		}
		return fail(400, { errors: { form: 'Verwijderen lukt nu niet. Probeer het opnieuw.' } });
	}
};
