import type { components } from '#lib/api/schema.js';

type Field = 'username' | 'password' | 'form';

const messages: Record<string, [Field, string]> = {
	DuplicateUserName: ['username', 'Deze naam is al in gebruik.'],
	InvalidUserName: ['username', 'Gebruik alleen letters, cijfers en - . _ @ +'],
	PasswordTooShort: ['password', 'Het wachtwoord moet minimaal 6 tekens hebben.']
};

export const field = (form: FormData, name: string) => {
	const value = form.get(name);
	return typeof value === 'string' ? value : '';
};

export async function userErrors(response: Response) {
	const errors: Partial<Record<Field, string>> = {};
	if (response.status === 400) {
		const problem =
			(await response.json()) as components['schemas']['HttpValidationProblemDetails'];
		for (const code of Object.keys(problem.errors ?? {})) {
			const [name, message] = messages[code] ?? [
				'form',
				'Opslaan lukt niet. Controleer de velden.'
			];
			errors[name] ??= message;
		}
	}
	if (Object.keys(errors).length === 0)
		errors.form = 'Opslaan lukt nu niet. Probeer het opnieuw.';
	return errors;
}
