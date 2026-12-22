import type { components } from '#lib/api/schema.js';
import type { IconName } from '#lib/components/icons.js';

export type User = components['schemas']['MeResponse'];

export type NavItem = { href: string; label: string; icon: IconName; sub?: string[] };

export const roleLabels: Record<string, string> = {
	Admin: 'Beheerder',
	Employee: 'Medewerker',
	Guest: 'Gast'
};

export const homeFor = (user: User) => (user.role === 'Guest' ? '/menu' : '/bestellingen');

const account: NavItem = { href: '/account', label: 'Account', icon: 'user' };
const staff: NavItem[] = [
	{ href: '/bestellingen', label: 'Bestellingen', icon: 'kanban' },
	{ href: '/bestellen', label: 'Bestellen', icon: 'plus-circle' },
	{ href: '/voorraad', label: 'Voorraad', icon: 'box' }
];

export const adminItems: NavItem[] = [
	{ href: '/producten', label: 'Producten', icon: 'tag' },
	{ href: '/events', label: 'Events', icon: 'calendar' },
	{ href: '/gebruikers', label: 'Gebruikers', icon: 'users' }
];

export function navFor(user: User): { tabs: NavItem[]; top: NavItem[] } {
	if (user.role === 'Admin') {
		return {
			tabs: [
				...staff,
				{
					href: '/meer',
					label: 'Meer',
					icon: 'dots',
					sub: [...adminItems, account].map((item) => item.href)
				}
			],
			top: [...staff, ...adminItems]
		};
	}
	if (user.role === 'Employee') return { tabs: [...staff, account], top: staff };
	const menu: NavItem = { href: '/menu', label: 'Menu', icon: 'glass' };
	const orders: NavItem = { href: '/mijn-bestellingen', label: 'Bestellingen', icon: 'receipt' };
	return {
		tabs: [menu, orders, account],
		top: [menu, { ...orders, label: 'Mijn bestellingen' }]
	};
}

export const isActive = (path: string, href: string) =>
	path === href || path.startsWith(href + '/');

export const isItemActive = (path: string, item: NavItem) =>
	[item.href, ...(item.sub ?? [])].some((href) => isActive(path, href));
