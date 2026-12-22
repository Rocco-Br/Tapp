import type { MenuCategory, MenuProduct } from '#lib/menu.js';

export const maxItems = 10;

export type CartLine = { productId: number; name: string; optionIds: number[]; quantity: number };

export type PricedLine = CartLine & {
	product?: MenuProduct;
	optionsText: string;
	priceCents: number;
};

const isLine = (line: unknown): line is CartLine => {
	const { productId, name, optionIds, quantity } = (line ?? {}) as Partial<CartLine>;
	return (
		Number.isInteger(productId) &&
		typeof name === 'string' &&
		Array.isArray(optionIds) &&
		optionIds.every(Number.isInteger) &&
		Number.isInteger(quantity) &&
		quantity! > 0
	);
};

const sameOptions = (a: number[], b: number[]) =>
	a.length === b.length && a.every((id) => b.includes(id));

// crypto.randomUUID does not exist on plain http
const newKey = () =>
	Array.from(crypto.getRandomValues(new Uint8Array(16)), (byte) =>
		byte.toString(16).padStart(2, '0')
	)
		.join('')
		.replace(/^(.{8})(.{4})(.{4})(.{4})/, '$1-$2-$3-$4-');

export class Cart {
	lines = $state<CartLine[]>([]);
	count = $derived(this.lines.reduce((sum, line) => sum + line.quantity, 0));
	room = $derived(maxItems - this.count);
	orderKey = $state<string>();
	#storageKey: string;

	constructor(owner: string) {
		this.#storageKey = `tapp-cart:${owner}`;
	}

	load() {
		let saved = null as { lines?: unknown; orderKey?: unknown } | null;
		try {
			saved = JSON.parse(localStorage.getItem(this.#storageKey) ?? 'null') as typeof saved;
		} catch {
			// an unreadable cart is an empty cart
		}
		const stored = Array.isArray(saved) ? saved : saved?.lines;
		const lines = Array.isArray(stored) ? stored.filter(isLine) : [];
		this.lines = lines;
		if (typeof saved?.orderKey === 'string') this.orderKey = saved.orderKey;
		else if (lines.length) this.#save(lines);
	}

	#save(lines = this.lines) {
		const orderKey = lines.length ? newKey() : undefined;
		this.orderKey = orderKey;
		localStorage.setItem(this.#storageKey, JSON.stringify({ lines, orderKey }));
	}

	find(productId: number, optionIds: number[] = []) {
		return this.lines.find(
			(line) => line.productId === productId && sameOptions(line.optionIds, optionIds)
		);
	}

	quantityOf(productId: number) {
		return this.lines
			.filter((line) => line.productId === productId)
			.reduce((sum, line) => sum + line.quantity, 0);
	}

	add(product: MenuProduct, optionIds: number[] = [], quantity = 1) {
		quantity = Math.min(quantity, this.room);
		if (quantity < 1) return;
		const line = this.find(product.id, optionIds);
		if (line) line.quantity += quantity;
		else this.lines.push({ productId: product.id, name: product.name, optionIds, quantity });
		this.#save();
	}

	setQuantity(line: CartLine, quantity: number) {
		const target = this.find(line.productId, line.optionIds);
		if (!target) return;
		if (quantity < 1) return this.remove(target);
		target.quantity = Math.min(quantity, target.quantity + this.room);
		this.#save();
	}

	remove(line: CartLine) {
		const target = this.find(line.productId, line.optionIds);
		this.lines = this.lines.filter((other) => other !== target);
		this.#save();
	}

	clear() {
		this.lines = [];
		this.#save();
	}

	priced(menu: MenuCategory[]): PricedLine[] {
		const products = menu.flatMap((category) => category.products);
		return this.lines.map((line) => {
			const product = products.find((product) => product.id === line.productId);
			const options = product?.optionGroups.map((group) =>
				group.options.find((option) => line.optionIds.includes(option.id))
			);
			const valid =
				product &&
				options!.every(Boolean) &&
				line.optionIds.length === product.optionGroups.length;
			return {
				...line,
				product: valid ? product : undefined,
				optionsText: valid ? options!.map((option) => option!.name).join(', ') : '',
				priceCents: valid ? product.priceCents * line.quantity : 0
			};
		});
	}
}

export const totalCents = (lines: PricedLine[]) =>
	lines.reduce((sum, line) => sum + line.priceCents, 0);
