import type { User } from '#lib/session.js';

declare global {
	namespace App {
		interface Locals {
			user: User | null;
		}
	}
}

export {};
