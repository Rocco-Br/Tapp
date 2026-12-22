import { problemErrors } from './api.js';

const messages: Record<string, ['username' | 'password', string]> = {
	DuplicateUserName: ['username', 'Deze naam is al in gebruik.'],
	InvalidUserName: ['username', 'Gebruik alleen letters, cijfers en - . _ @ +'],
	PasswordTooShort: ['password', 'Het wachtwoord moet minimaal 6 tekens hebben.']
};

export async function userErrors(
	response: Response,
	values: { username?: string; password?: string }
) {
	const errors = await problemErrors(response, messages);
	if (errors.username && !values.username) errors.username = 'Vul een gebruikersnaam in.';
	if (errors.password && !values.password) errors.password = 'Vul een wachtwoord in.';
	return errors;
}
