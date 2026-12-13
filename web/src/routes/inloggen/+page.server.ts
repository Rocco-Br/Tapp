import { error, fail, redirect } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { homeFor, type User } from '#lib/session.js';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = ({ locals, url }) => {
	if (locals.user) redirect(303, homeFor(locals.user));
	return { expired: url.searchParams.get('sessie') === 'verlopen' };
};

export const actions: Actions = {
	default: async ({ request, fetch }) => {
		const form = await request.formData();
		const text = (name: string) => {
			const value = form.get(name);
			return typeof value === 'string' ? value : '';
		};
		const username = text('username');
		const body: components['schemas']['LoginRequest'] = {
			username,
			password: text('password')
		};
		const response = await fetch('/api/auth/login', {
			method: 'POST',
			headers: { 'content-type': 'application/json' },
			body: JSON.stringify(body)
		});

		if (response.ok) redirect(303, homeFor((await response.json()) as User));
		if (response.status === 423) {
			return fail(423, {
				username,
				message: 'Te veel pogingen. Probeer het over een paar minuten opnieuw.',
				wrongPassword: false
			});
		}
		if (response.status === 400 || response.status === 401) {
			return fail(401, {
				username,
				message: 'Gebruikersnaam of wachtwoord klopt niet. Probeer het opnieuw.',
				wrongPassword: true
			});
		}
		error(502, 'Inloggen lukt nu niet. Probeer het zo opnieuw.');
	}
};
