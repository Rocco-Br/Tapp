import { spawn } from 'node:child_process';
import { resolve } from 'node:path';
import { FileSystemConfigLoader, HtmlValidate, formatterFactory } from 'html-validate';

const pages = ['/', '/inloggen'];
const port = 4173;
const base = `http://localhost:${port}`;

const server = spawn('node', ['build'], {
	env: { ...process.env, PORT: String(port) },
	stdio: 'inherit'
});

/** @param {string} path */
async function get(path) {
	for (let i = 0; i < 50; i++) {
		try {
			return await fetch(base + path);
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
	for (const page of pages) {
		const response = await get(page);
		const report = await validator.validateString(await response.text(), resolve('page.html'));
		if (!response.ok || !report.valid) {
			valid = false;
			console.error(`${page}: HTTP ${response.status}`);
			console.error(format(report.results));
		}
	}
	console.log(valid ? `HTML valid: ${pages.length} page(s)` : 'HTML invalid');
	process.exitCode = valid ? 0 : 1;
} finally {
	server.kill();
}
