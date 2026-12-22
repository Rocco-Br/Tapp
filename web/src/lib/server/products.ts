import { error, fail, redirect, type RequestEvent } from '@sveltejs/kit';
import type { components } from '#lib/api/schema.js';
import { api, field, jsonBody, problemErrors } from './api.js';

type Field = 'name' | 'description' | 'category' | 'price' | 'stock' | 'groups' | 'form';

const messages: Record<string, [Field, string]> = {
	NameRequired: ['name', 'Vul een naam in.'],
	NameTooLong: ['name', 'Gebruik maximaal 100 tekens.'],
	DescriptionTooLong: ['description', 'Gebruik maximaal 500 tekens.'],
	CategoryRequired: ['category', 'Vul een categorie in.'],
	CategoryTooLong: ['category', 'Gebruik maximaal 50 tekens.'],
	PriceInvalid: ['price', 'Vul een prijs in.'],
	PriceTooHigh: ['price', 'Maximaal € 1000.'],
	StockItemUnknown: ['stock', 'Kies bij elke regel een voorraaditem.'],
	StockItemDuplicate: ['stock', 'Kies elk voorraaditem maar één keer.'],
	StockAmountInvalid: ['stock', 'Vul een hoeveelheid van 1 of meer in.'],
	OptionGroupNameInvalid: ['groups', 'Geef elke optiegroep een naam.'],
	OptionGroupEmpty: ['groups', 'Geef elke optiegroep minstens één optie.'],
	OptionNameInvalid: ['groups', 'Geef elke optie een naam.'],
	OptionStockItemUnknown: ['groups', 'Kies bij elke optie een voorraaditem.'],
	OptionStockItemDuplicate: ['groups', 'Kies per optie elk voorraaditem maar één keer.'],
	OptionStockAmountInvalid: ['groups', 'Vul bij elke optie een hoeveelheid van 1 of meer in.'],
	OptionUnknown: ['form', 'Dit product is net gewijzigd. Laad de pagina opnieuw.']
};

export const missingProduct = 'Dit product bestaat niet.';

export function parseCents(price: string) {
	const [, euros, decimals = ''] = /^(?:€\s*)?(\d+)(?:[.,](\d{1,2}))?$/.exec(price) ?? [];
	const cents = Number(euros) * 100 + Number(decimals.padEnd(2, '0'));
	return euros ? Math.min(cents, 2 ** 31 - 1) : -1;
}

const isInt32 = (value: unknown): value is number =>
	Number.isInteger(value) && Math.abs(value as number) < 2 ** 31;
const whole = (value: unknown) => (isInt32(value) ? value : 0);
const id = (value: unknown) => (isInt32(value) ? value : null);
const text = (value: unknown) => (typeof value === 'string' ? value.trim() : '');
const list = (value: unknown): Record<string, unknown>[] =>
	Array.isArray(value)
		? (value as unknown[]).filter(
				(item): item is Record<string, unknown> => typeof item === 'object' && item !== null
			)
		: [];

const stockAmounts = (value: unknown) =>
	list(value).map((row) => ({ stockItemId: whole(row.stockItemId), amount: whole(row.amount) }));

const optionGroups = (value: unknown) =>
	list(value).map((group) => ({
		id: id(group.id),
		name: text(group.name),
		options: list(group.options).map((option) => ({
			id: id(option.id),
			name: text(option.name),
			stockAmounts: stockAmounts(option.stockAmounts)
		}))
	}));

function json(form: FormData, name: string): unknown {
	try {
		return JSON.parse(field(form, name));
	} catch {
		return null;
	}
}

export async function loadStockItems(event: RequestEvent) {
	const response = await api(event, '/api/stock');
	if (!response.ok) error(502, 'Voorraad laden lukt nu niet. Probeer het zo opnieuw.');
	return (await response.json()) as components['schemas']['StockItemDto'][];
}

export async function saveProduct(event: RequestEvent, method: 'POST' | 'PUT', path: string) {
	const form = await event.request.formData();
	const values = {
		name: field(form, 'name').trim(),
		description: field(form, 'description').trim(),
		category: field(form, 'category').trim(),
		price: field(form, 'price').trim(),
		is18Plus: form.has('is18Plus'),
		isHidden: form.has('isHidden'),
		stockAmounts: stockAmounts(json(form, 'stockAmounts')),
		optionGroups: optionGroups(json(form, 'optionGroups'))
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
