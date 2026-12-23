import { beforeEach, expect, test, vi } from 'vitest';
import { Cart, maxItems, totalCents } from './cart.svelte.js';
import type { MenuProduct } from './menu.js';

const storageKey = 'tapp-cart:sanne';
const uuid = /^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$/;

const beer: MenuProduct = {
	id: 1,
	name: 'Bier',
	description: '',
	priceCents: 250,
	is18Plus: true,
	isSoldOut: false,
	optionGroups: [],
	pictureId: null
};
const cola: MenuProduct = {
	...beer,
	id: 2,
	name: 'Cola',
	is18Plus: false,
	optionGroups: [
		{
			id: 1,
			name: 'Type',
			options: [
				{ id: 10, name: 'Zero', isSoldOut: false },
				{ id: 11, name: 'Normaal', isSoldOut: false }
			]
		},
		{ id: 2, name: 'IJs', options: [{ id: 20, name: 'Met ijs', isSoldOut: false }] }
	]
};

let storage: Map<string, string>;

beforeEach(() => {
	storage = new Map();
	vi.stubGlobal('localStorage', {
		getItem: (key: string) => storage.get(key) ?? null,
		setItem: (key: string, value: string) => storage.set(key, value)
	});
});

function load() {
	const cart = new Cart('sanne');
	cart.load();
	return cart;
}

test('adding a product again raises its quantity', () => {
	const cart = load();
	cart.add(beer);
	cart.add(beer, [], 2);
	expect(cart.lines).toEqual([{ productId: 1, name: 'Bier', optionIds: [], quantity: 3 }]);
	expect(cart.count).toBe(3);
});

test('stops at 10 items', () => {
	const cart = load();
	cart.add(beer, [], 8);
	cart.add(cola, [10, 20], 5);
	expect(cart.lines.map((line) => line.quantity)).toEqual([8, 2]);
	expect(cart.room).toBe(0);

	const { orderKey } = cart;
	cart.add(beer);
	expect(cart.count).toBe(maxItems);
	expect(cart.orderKey).toBe(orderKey);

	cart.setQuantity(cart.lines[1], 9);
	expect(cart.count).toBe(maxItems);
});

test('a quantity of 0 removes the line', () => {
	const cart = load();
	cart.add(beer);
	cart.setQuantity(cart.lines[0], 0);
	expect(cart.lines).toEqual([]);
});

test('other options are another line, the same options in another order are not', () => {
	const cart = load();
	cart.add(cola, [10, 20]);
	cart.add(cola, [11, 20]);
	cart.add(cola, [20, 10]);
	expect(cart.lines.map((line) => [line.optionIds, line.quantity])).toEqual([
		[[10, 20], 2],
		[[11, 20], 1]
	]);
	expect(cart.quantityOf(cola.id)).toBe(3);
});

test('prices come from the menu and a line that no longer fits it has no product', () => {
	const cart = load();
	cart.add(beer);
	cart.add(cola, [10, 20], 2);
	cart.add(cola, [99, 20]);
	const lines = cart.priced([{ name: 'Fris', products: [cola] }]);
	expect(lines.map((line) => [line.product?.name, line.optionsText, line.priceCents])).toEqual([
		[undefined, '', 0],
		['Cola', 'Zero, Met ijs', 500],
		[undefined, '', 0]
	]);
	expect(totalCents(lines)).toBe(500);
});

test('every change of the cart gives a new order key', () => {
	const cart = load();
	const keys: (string | undefined)[] = [];
	cart.add(beer);
	keys.push(cart.orderKey);
	cart.add(beer);
	keys.push(cart.orderKey);
	cart.setQuantity(cart.lines[0], 1);
	keys.push(cart.orderKey);
	cart.add(cola, [10, 20]);
	keys.push(cart.orderKey);
	cart.remove(cart.lines[0]);
	keys.push(cart.orderKey);
	for (const key of keys) expect(key).toMatch(uuid);
	expect(new Set(keys).size).toBe(keys.length);

	cart.clear();
	expect(cart.orderKey).toBeUndefined();
});

test('a reload keeps the lines and the order key', () => {
	const cart = load();
	cart.add(cola, [10, 20], 2);
	const reloaded = load();
	expect(reloaded.lines).toEqual(cart.lines);
	expect(reloaded.orderKey).toBe(cart.orderKey);
});

test('a cart saved before order keys existed gets a key that survives a reload', () => {
	const lines = [{ productId: 1, name: 'Bier', optionIds: [], quantity: 2 }];
	storage.set(storageKey, JSON.stringify(lines));
	const cart = load();
	expect(cart.lines).toEqual(lines);
	expect(cart.orderKey).toMatch(uuid);
	expect(load().orderKey).toBe(cart.orderKey);
});

test.each(['{broken', 'null', '7', '{"lines":"x"}', '[null,{"productId":1}]'])(
	'unreadable storage %s is an empty cart',
	(saved) => {
		storage.set(storageKey, saved);
		const cart = load();
		expect(cart.lines).toEqual([]);
		cart.add(beer);
		expect(load().count).toBe(1);
	}
);
