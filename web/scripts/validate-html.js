import { spawn } from 'node:child_process';
import { resolve } from 'node:path';
import { FileSystemConfigLoader, HtmlValidate, formatterFactory } from 'html-validate';

// without an API every page but the login page is the outage page
const pages = { '/': 502, '/inloggen': 200 };
const port = 4173;
const base = `http://localhost:${port}`;

const server = spawn('node', ['build'], {
	env: { ...process.env, PORT: String(port), API_URL: 'http://localhost:1' },
	stdio: 'inherit'
});

/** @param {string} path */
async function get(path) {
	for (let i = 0; i < 50; i++) {
		try {
			return await fetch(base + path, { headers: { accept: 'text/html' } });
		} catch {
			await new Promise((resolve) => setTimeout(resolve, 200));
		}
	}
	throw new Error(`Server did not start on ${base}`);
}

try {
	const validator = new HtmlValidate(new FileSystemConfigLoader());
	const format = formatterFactory('stylish');
	let valid = true;
	for (const [page, status] of Object.entries(pages)) {
		const response = await get(page);
		const report = await validator.validateString(await response.text(), resolve('page.html'));
		if (response.status !== status || !report.valid) {
			valid = false;
			console.error(`${page}: HTTP ${response.status}`);
			console.error(format(report.results));
		}
	}
	console.log(valid ? `HTML valid: ${Object.keys(pages).length} page(s)` : 'HTML invalid');
	process.exitCode = valid ? 0 : 1;
} finally {
	server.kill();
}
