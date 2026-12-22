import { redirect } from '@sveltejs/kit';
import { api } from '#lib/server/api.js';
import type { RequestHandler } from './$types';

export const POST: RequestHandler = async (event) => {
	await api(event, '/api/auth/logout', { method: 'POST' });
	redirect(303, '/inloggen');
};

// the retry link on the outage page lands here with GET after a failed logout
export const GET: RequestHandler = () => redirect(303, '/account');
