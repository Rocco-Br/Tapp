const euros = new Intl.NumberFormat('nl-NL', { style: 'currency', currency: 'EUR' });

export const euro = (cents: number) => euros.format(cents / 100);

export const priceInput = (cents: number) => (cents / 100).toFixed(2).replace('.', ',');

export type StockRow = { stockItemId: number; amount: number | null };

export type OptionRow = { id: number | null; name: string; stockAmounts: StockRow[] };

export type GroupRow = { id: number | null; name: string; options: OptionRow[] };
