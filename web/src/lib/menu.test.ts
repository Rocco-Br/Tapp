import { expect, test } from 'vitest';
import { categoryLook } from './menu.js';

test.each([
	['Bier', 'beer', 'beer'],
	['Alcoholvrij bier', 'beer', 'beer'],
	['Wijn & bubbels', 'wine', 'wine'],
	['Fris', 'soda', 'soda'],
	['Frisse wijnen', 'wine', 'wine'],
	['Water en sappen', 'soda', 'soda'],
	['IJsthee', 'soda', 'soda'],
	['Koffie en thee', 'coffee', 'coffee'],
	['Warme dranken', 'coffee', 'coffee'],
	['SNACKS', 'snack', 'snack'],
	['Cocktails', 'other', 'glass'],
	['', 'other', 'glass'],
	[null, 'other', 'glass']
])('category %s gets the %s tint and the %s drawing', (category, tint, drink) => {
	expect(categoryLook(category)).toEqual({ tint: `var(--color-tint-${tint})`, drink });
});
