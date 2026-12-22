import { spawn } from 'node:child_process';
import { once } from 'node:events';
import { resolve } from 'node:path';
import { FileSystemConfigLoader, HtmlValidate, formatterFactory } from 'html-validate';
import { stubApi } from './stub-api.js';

/** @type {Record<string, Record<string, number>>} */
const pages = {
	'': { '/inloggen': 200, '/inloggen?sessie=verlopen': 200 },
	'down=/api/auth/me': { '/': 502 },
	'role=Guest; down=/api/events/current': { '/menu': 502 },
	'role=Guest; down=/api/menu': { '/menu': 502 },
	'role=Guest': {
		'/menu': 200,
		'/mijn-bestellingen?geplaatst=1': 200,
		'/account': 200,
		'/bestaat-niet': 404
	},
	'role=Guest; event=none': { '/menu': 200, '/mijn-bestellingen': 200 },
	'role=Employee': {
		'/bestellingen?geplaatst=2': 200,
		'/bestellingen/1': 200,
		'/bestellingen/2?kolom=bereiding': 200,
		'/bestellen': 200,
		'/bestellen?gast=verwijderd&q=niemand': 200,
		'/bestellen/g1': 200,
		'/voorraad': 200,
		'/account': 200
	},
	'role=Employee; event=none': { '/bestellingen': 200, '/bestellen': 200 },
	'role=Admin': {
		'/bestellingen': 200,
		'/voorraad': 200,
		'/voorraad/nieuw': 200,
		'/voorraad/1?opgeslagen': 200,
		'/voorraad/3': 200,
		'/producten': 200,
		'/producten/nieuw': 200,
		'/producten/1?opgeslagen': 200,
		'/producten/2': 200,
		'/producten/99': 404,
		'/events': 200,
		'/gebruikers': 200,
		'/gebruikers/nieuw': 200,
		'/gebruikers/a1': 200,
		'/gebruikers/g1?opgeslagen': 200,
		'/gebruikers/g2': 200,
		'/meer': 200,
		'/account': 200
	},
	'role=Admin; event=none': { '/bestellingen': 200, '/bestellen': 200, '/events': 200 }
};
const port = 4173;
const base = `http://localhost:${port}`;

stubApi.listen(0, 'localhost');
await once(stubApi, 'listening');
const { port: apiPort } = /** @type {import('node:net').AddressInfo} */ (stubApi.address());

const server = spawn('node', ['build'], {
	env: { ...process.env, PORT: String(port), API_URL: `http://localhost:${apiPort}` },
	stdio: 'inherit'
});
server.once('exit', (code) => code && process.exit(code));

/** @param {string} path @param {string} cookie */
async function get(path, cookie) {
	for (let i = 0; i < 50; i++) {
		try {
			// a redirect must fail the check, or it would validate another page
			return await fetch(base + path, {
				headers: { accept: 'text/html', cookie },
				redirect: 'manual'
			});
		} catch {
			await new Promise((resolve) => setTimeout(resolve, 200));
		}
	}
	throw new Error(`Server did not start on ${base}`);
}

try {
	const validator = new HtmlValidate(new FileSystemConfigLoader());
	const format = formatterFactory('stylish');
	let checked = 0;
	let valid = true;
	for (const [cookie, paths] of Object.entries(pages)) {
		for (const [page, status] of Object.entries(paths)) {
			const response = await get(page, cookie);
			const report = await validator.validateString(
				await response.text(),
				resolve('page.html')
			);
			checked++;
			if (response.status !== status || !report.valid) {
				valid = false;
				console.error(`${page} (${cookie}): HTTP ${response.status}`);
				console.error(format(report.results));
			}
		}
	}
	console.log(valid ? `HTML valid: ${checked} page(s)` : 'HTML invalid');
	process.exitCode = valid ? 0 : 1;
} finally {
	server.kill();
	stubApi.close();
}
