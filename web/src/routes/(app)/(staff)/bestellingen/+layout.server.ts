import { loadOrders } from '#lib/server/orders.js';
import type { LayoutServerLoad } from './$types';

export const load: LayoutServerLoad = async (event) => ({ orders: await loadOrders(event) });
