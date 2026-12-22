import { tick } from 'svelte';
import type { ActionResult } from '$app/forms';

export async function focusResult(form: HTMLFormElement, { type }: ActionResult) {
	await tick();
	if (type === 'success') {
		form.querySelector<HTMLElement>('button:not([type="button"])')?.focus({
			preventScroll: true
		});
	}
	if (type !== 'failure') return;
	const target =
		form.querySelector<HTMLElement>('[aria-describedby$="-error"]') ??
		form.querySelector<HTMLElement>('[role="alert"]');
	if (!target) return;
	if (!target.matches('input, textarea')) target.tabIndex = -1;
	target.focus({ preventScroll: true });
	const message = document.getElementById(target.getAttribute('aria-describedby') ?? '');
	(message ?? target).scrollIntoView({ block: 'center' });
}
