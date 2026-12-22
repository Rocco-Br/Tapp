import { createContext } from 'svelte';
import type { Order } from '#lib/orders.js';

export type Board = {
	readonly orders: Order[] | null;
	readonly now: number;
	readonly time: Intl.DateTimeFormat;
	readonly search: string;
};

export const [getBoard, setBoard] = createContext<Board>();
