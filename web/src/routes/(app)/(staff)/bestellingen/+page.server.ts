import { loadOrders } from '#lib/server/orders.js';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => ({ orders: await loadOrders(event) });
