import { problemErrors } from './api.js';

const messages: Record<string, ['username' | 'password', string]> = {
	DuplicateUserName: ['username', 'Deze naam is al in gebruik.'],
	InvalidUserName: ['username', 'Gebruik alleen letters, cijfers en - . _ @ +'],
	PasswordTooShort: ['password', 'Het wachtwoord moet minimaal 6 tekens hebben.']
};

export const userErrors = (response: Response) => problemErrors(response, messages);
