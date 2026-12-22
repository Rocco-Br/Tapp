import type { components } from '#lib/api/schema.js';
import type { IconName } from '#lib/components/icons.js';

export type MenuCategory = components['schemas']['MenuCategoryDto'];

export type MenuProduct = components['schemas']['MenuProductDto'];

const categoryIcons: [RegExp, IconName][] = [
	[/bier|pils/i, 'beer'],
	[/wijn|bubbels|prosecco|champagne/i, 'wine'],
	[/koffie|\bthee|warme? dr/i, 'coffee'],
	[/snack|hap|eten/i, 'snack']
];

export const categoryIcon = (category: string) =>
	categoryIcons.find(([name]) => name.test(category))?.[1] ?? 'glass';
