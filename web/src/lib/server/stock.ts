import { error, fail, redirect, type RequestEvent } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api, field, jsonBody, problemErrors } from './api.js';

const messages: Record<string, ['name' | 'unit' | 'lowAt', string]> = {
	NameRequired: ['name', 'Vul een naam in.'],
	NameTooLong: ['name', 'Gebruik maximaal 100 tekens.'],
	UnitRequired: ['unit', 'Vul een eenheid in.'],
	UnitTooLong: ['unit', 'Gebruik maximaal 50 tekens.'],
	LowAtNegative: ['lowAt', 'Vul een getal van 0 of meer in.']
};

export const missingItem = 'Dit voorraaditem bestaat niet.';

export async function saveItem(event: RequestEvent, method: 'POST' | 'PUT', path: string) {
	const form = await event.request.formData();
	const values = {
		name: field(form, 'name').trim(),
		unit: field(form, 'unit').trim(),
		lowAt: field(form, 'lowAt').trim()
	};
	const body: components['schemas']['StockItemRequest'] = {
		...values,
		lowAt: /^\d{1,9}$/.test(values.lowAt) ? Number(values.lowAt) : -1
	};
	const response = await api(event, path, jsonBody(method, body));
	if (response.ok) {
		const item = (await response.json()) as components['schemas']['StockItemDto'];
		redirect(303, `/voorraad/${item.id}?opgeslagen`);
	}
	if (response.status === 404) error(404, missingItem);
	return fail(400, { values, errors: await problemErrors(response, messages) });
}
