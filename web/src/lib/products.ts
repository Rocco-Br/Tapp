const euros = new Intl.NumberFormat('nl-NL', { style: 'currency', currency: 'EUR' });

export const euro = (cents: number) => euros.format(cents / 100);
