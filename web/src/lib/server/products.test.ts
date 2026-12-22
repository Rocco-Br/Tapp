import { expect, test } from 'vitest';
import { parseCents } from './products.js';

test.each([
	['3,50', 350],
	['3.50', 350],
	['3,5', 350],
	['3', 300],
	['0', 0],
	['€ 12,05', 1205],
	['1000', 100_000]
])('reads %s as %i cents', (price, cents) => {
	expect(parseCents(price)).toBe(cents);
});

test.each(['', 'gratis', '-1', '3,505', '3,', ',50', '1.000,00', '3 50'])(
	'refuses "%s"',
	(price) => {
		expect(parseCents(price)).toBe(-1);
	}
);

test('keeps a huge price within the int32 the API accepts', () => {
	expect(parseCents('99999999999')).toBe(2 ** 31 - 1);
});
