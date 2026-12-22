import { error, fail, redirect, type RequestEvent } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api, field, jsonBody, problemErrors } from './api.js';

const messages: Record<string, ['name' | 'unit' | 'lowAt', string]> = {
	NameRequired: ['name', 'Vul een naam in.'],
	NameTooLong: ['name', 'Gebruik maximaal 100 tekens.'],
	NameTaken: ['name', 'Deze naam is al in gebruik.'],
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

const correctionMessages: Record<string, ['delta' | 'reason', string]> = {
	DeltaZero: ['delta', 'Vul een aantal in, zoals +24 of −2.'],
	DeltaTooLarge: ['delta', 'Vul maximaal 1.000.000 in.'],
	BelowZero: ['delta', 'De voorraad kan niet onder 0.'],
	ReasonRequired: ['reason', 'Kies of typ een reden.'],
	ReasonTooLong: ['reason', 'Gebruik maximaal 200 tekens.']
};

export async function correctItem(event: RequestEvent) {
	const form = await event.request.formData();
	const correction = { delta: field(form, 'delta').trim(), reason: field(form, 'reason').trim() };
	const [, sign, amount] = /^([+\-−]?)\s*(\d{1,7})$/.exec(correction.delta) ?? [];
	const body: components['schemas']['StockCorrectionRequest'] = {
		delta: amount ? (sign === '' || sign === '+' ? 1 : -1) * Number(amount) : 0,
		reason: correction.reason
	};
	const response = await api(
		event,
		`/api/stock/${event.params.id}/corrections`,
		jsonBody('POST', body)
	);
	if (response.ok) return { corrected: true };
	if (response.status === 404) error(404, missingItem);
	return fail(400, {
		correction,
		correctionErrors: await problemErrors(response, correctionMessages)
	});
}
