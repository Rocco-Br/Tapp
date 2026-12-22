import { fail, redirect } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api, field, jsonBody } from '#lib/server/api.js';
import { userErrors } from '#lib/server/users.js';
import type { Actions } from './$types';

export const actions: Actions = {
	default: async (event) => {
		const form = await event.request.formData();
		const body: components['schemas']['CreateUserRequest'] = {
			username: field(form, 'username').trim(),
			password: field(form, 'password'),
			role: field(form, 'role'),
			is18Plus: form.has('is18Plus')
		};
		const response = await api(event, '/api/users', jsonBody('POST', body));
		if (response.ok) {
			const user = (await response.json()) as components['schemas']['UserDto'];
			redirect(303, `/gebruikers/${user.id}?opgeslagen`);
		}
		const values = { username: body.username, role: body.role, is18Plus: body.is18Plus };
		return fail(400, { values, errors: await userErrors(response, body) });
	}
};
