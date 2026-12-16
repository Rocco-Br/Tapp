import { error, fail, redirect, type RequestEvent } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api, field, jsonBody, problemErrors } from './api.js';

const messages: Record<string, ['name' | 'description' | 'category' | 'price', string]> = {
	NameRequired: ['name', 'Vul een naam in.'],
	NameTooLong: ['name', 'Gebruik maximaal 100 tekens.'],
	DescriptionTooLong: ['description', 'Gebruik maximaal 500 tekens.'],
	CategoryRequired: ['category', 'Vul een categorie in.'],
	CategoryTooLong: ['category', 'Gebruik maximaal 50 tekens.'],
	PriceInvalid: ['price', 'Vul een prijs in.']
};

export const missingProduct = 'Dit product bestaat niet.';

export function parseCents(price: string) {
	const [, euros, decimals = ''] = /^(?:€\s*)?(\d{1,7})(?:[.,](\d{1,2}))?$/.exec(price) ?? [];
	return euros ? Number(euros) * 100 + Number(decimals.padEnd(2, '0')) : -1;
}

export async function saveProduct(event: RequestEvent, method: 'POST' | 'PUT', path: string) {
	const form = await event.request.formData();
	const values = {
		name: field(form, 'name').trim(),
		description: field(form, 'description').trim(),
		category: field(form, 'category').trim(),
		price: field(form, 'price').trim(),
		is18Plus: form.has('is18Plus'),
		isHidden: form.has('isHidden')
	};
	const { price, ...rest } = values;
	const body: components['schemas']['ProductRequest'] = {
		...rest,
		priceCents: parseCents(price)
	};
	const response = await api(event, path, jsonBody(method, body));
	if (response.ok) {
		const product = (await response.json()) as components['schemas']['ProductDto'];
		redirect(303, `/producten/${product.id}?opgeslagen`);
	}
	if (response.status === 404) error(404, missingProduct);
	return fail(400, { values, errors: await problemErrors(response, messages) });
}
