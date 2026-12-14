import type { components } from '#lib/api/schema.js';

type StockItem = components['schemas']['StockItemDto'];

export const stockLabel = ({ quantity, lowAt }: Pick<StockItem, 'quantity' | 'lowAt'>) =>
	quantity === 0 ? 'Op' : quantity <= lowAt ? 'Bijna op' : undefined;
