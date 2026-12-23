import type { components } from '#lib/api/schema.js';

export type MenuCategory = components['schemas']['MenuCategoryDto'];

export type MenuProduct = components['schemas']['MenuProductDto'];

export type DrinkName = 'beer' | 'tulip' | 'wine' | 'soda' | 'coffee' | 'snack' | 'glass';

const categoryWords = [
	[/bier|pils/i, 'beer'],
	[/wijn|bubbels|prosecco|champagne/i, 'wine'],
	[/koffie|\bthee|warme? dr/i, 'coffee'],
	[/snack|hap|eten/i, 'snack'],
	[/fris|cola|limonade|water|ijsthee|sap(pen)?\b/i, 'soda']
] as const;

const categoryDrink = (category: string | null) =>
	categoryWords.find(([words]) => category && words.test(category))?.[1] ?? 'glass';

export const categoryLook = (category: string | null): { tint: string; drink: DrinkName } => {
	const drink = categoryDrink(category);
	return { tint: `var(--color-tint-${drink === 'glass' ? 'other' : drink})`, drink };
};

export const categoryIcon = (category: string) => {
	const drink = categoryDrink(category);
	return drink === 'soda' ? 'glass' : drink;
};
