import { createServer } from 'node:http';

/** @typedef {import('../src/lib/api/schema.js').components['schemas']} Schemas */

const now = new Date().toISOString();
const pictureId = '0b0f5c1e-6a57-4c0e-9d1c-3f1f0a6f2d11';

/** @type {Schemas['EventDto']} */
const event = { id: 2, name: 'Oud & Nieuw', startedAt: now, endedAt: null };

/** @type {Schemas['UserDto'][]} */
const users = [
	{ id: 'a1', username: 'Admin', role: 'Admin', is18Plus: true, hasOrders: false },
	{ id: 'e1', username: 'Employee', role: 'Employee', is18Plus: true, hasOrders: true },
	{ id: 'g1', username: 'Guest', role: 'Guest', is18Plus: false, hasOrders: true },
	{ id: 'g2', username: 'Zoë', role: 'Guest', is18Plus: true, hasOrders: false }
];

/** @type {Schemas['OrderStatus'][]} */
const statuses = ['New', 'Preparing', 'Served', 'Cancelled'];

// 12 orders, so the last column of the board is longer than the 5 it shows
const orders = Array.from({ length: 12 }, (_, i) => {
	/** @type {Schemas['OrderDto']} */
	const order = {
		id: i + 1,
		createdAt: now,
		status: statuses[i % 4],
		guestName: 'Guest',
		placedByName: i % 2 ? 'Employee' : 'Guest',
		lines: [
			{
				productName: 'Cola',
				optionsText: 'Zero',
				quantity: 2,
				unitPriceCents: 250,
				pictureId,
				category: 'Fris'
			},
			{
				productName: 'Chips',
				optionsText: '',
				quantity: 1,
				unitPriceCents: 150,
				pictureId: null,
				category: null
			}
		],
		totalCents: 650
	};
	return order;
});

/** @type {Schemas['StockItemDto'][]} */
const stock = [
	{ id: 1, name: 'Cola Zero', unit: 'fles', quantity: 24, lowAt: 5 },
	{ id: 2, name: 'Bier', unit: 'fles', quantity: 3, lowAt: 5 },
	{ id: 3, name: 'Chips', unit: 'zak', quantity: 0, lowAt: 5 }
];

/** @type {Schemas['StockLogEntryDto'][]} */
const log = [
	{ id: 2, delta: -2, reason: 'Kapot', user: 'Admin', at: now },
	{ id: 1, delta: 26, reason: 'Aangevuld', user: 'Admin', at: now }
];

/** @type {Schemas['ProductDto'][]} */
const products = [
	{
		id: 1,
		name: 'Cola',
		description: 'Koud & "bruisend"',
		category: 'Fris',
		priceCents: 250,
		is18Plus: false,
		isHidden: false,
		stockAmounts: [],
		optionGroups: [
			{
				id: 1,
				name: 'Type',
				options: [
					{ id: 1, name: 'Zero', stockAmounts: [{ stockItemId: 1, amount: 1 }] },
					{ id: 2, name: 'Normaal', stockAmounts: [] }
				]
			}
		],
		pictureId
	},
	{
		id: 2,
		name: 'Bier',
		description: '',
		category: 'Bier',
		priceCents: 300,
		is18Plus: true,
		isHidden: true,
		stockAmounts: [{ stockItemId: 2, amount: 1 }],
		optionGroups: [],
		pictureId: null
	}
];

/** @type {Schemas['MenuCategoryDto'][]} */
const menu = products.map(({ category, optionGroups, ...product }) => ({
	name: category,
	products: [
		{
			...product,
			isSoldOut: product.is18Plus,
			optionGroups: optionGroups.map((group) => ({
				...group,
				options: group.options.map((option) => ({ ...option, isSoldOut: false }))
			}))
		}
	]
}));

/** @type {Schemas['GuestDto'][]} */
const guests = users.filter((user) => user.role === 'Guest');

/** @type {Schemas['OrderCountsDto']} */
const counts = { total: 12, open: 6 };

/** @type {Schemas['EventDto'][]} */
const events = [{ ...event, id: 1, name: 'Zomerfeest', endedAt: now }];

/** @type {Record<string, unknown>} */
const answers = {
	'/api/events': events,
	'/api/events/2/order-counts': counts,
	'/api/guests': guests,
	'/api/menu': menu,
	'/api/products': products,
	'/api/stock': stock,
	'/api/stock/1/log': log,
	'/api/stock/3/log': [],
	'/api/users': users
};

// the cookie picks the scenario: role=Admin, event=none or down=/api/menu
export const stubApi = createServer((request, response) => {
	const path = request.url ?? '';
	const cookies = new URLSearchParams(request.headers.cookie?.replaceAll('; ', '&'));
	/** @type {Schemas['MeResponse'] | undefined} */
	const user = users.find((user) => user.role === cookies.get('role'));

	/** @param {number} status @param {unknown} [body] */
	const answer = (status, body) => {
		response.writeHead(status, { 'content-type': 'application/json' });
		response.end(body === undefined ? undefined : JSON.stringify(body));
	};

	if (cookies.get('down') === path) return answer(500);
	if (!user) return answer(401);
	if (path === '/api/auth/me') return answer(200, user);
	if (path === '/api/events/current' || path === '/api/orders') {
		if (cookies.get('event') === 'none') return answer(204);
		return answer(200, path === '/api/orders' ? orders : event);
	}
	return path in answers ? answer(200, answers[path]) : answer(404);
});
