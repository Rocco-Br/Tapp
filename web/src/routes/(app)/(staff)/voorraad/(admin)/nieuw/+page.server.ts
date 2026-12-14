import { saveItem } from '#lib/server/stock.js';
import type { Actions } from './$types';

export const actions: Actions = {
	default: (event) => saveItem(event, 'POST', '/api/stock')
};
