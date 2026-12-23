import { isRedirect, type RequestEvent } from '@sveltejs/kit';
import { expect, test, vi } from 'vitest';
import { fit, pictureError } from './picture.js';
import { saveWithPicture } from './saveWithPicture.js';

test.each([
	[4000, 3000, 1000, 750],
	[3024, 4032, 750, 1000],
	[1000, 1000, 1000, 1000],
	[640, 480, 640, 480],
	[20000, 3, 1000, 1]
])('fits %i x %i in %i x %i', (width, height, toWidth, toHeight) => {
	expect(fit(width, height)).toEqual({ width: toWidth, height: toHeight });
});

test('has a text for every error, also for a made-up code in the URL', () => {
	expect(pictureError('PictureTooLarge')).toContain('te groot');
	expect(pictureError('PictureTypeInvalid')).toBe('Kies een jpg, png of webp.');
	expect(pictureError('constructor')).toContain('Probeer het opnieuw');
});

async function save(picture: File | undefined, answers: Response[], method: 'POST' | 'PUT') {
	const body = new FormData();
	body.set('name', 'Cola');
	if (picture) body.set('picture', picture);
	const calls: string[] = [];
	const event = {
		request: new Request('http://localhost/producten/nieuw', { method: 'POST', body }),
		fetch: vi.fn((path: string, init: RequestInit) => {
			calls.push(`${init.method} ${path}`);
			return Promise.resolve(answers.shift());
		})
	} as unknown as RequestEvent;
	const path = method === 'POST' ? '/api/products' : '/api/products/7';
	const result: unknown = await saveWithPicture(event, method, path).catch((e: unknown) => e);
	return { calls, result, location: isRedirect(result) ? result.location : undefined };
}

const photo = new File(['photo'], 'cola.jpg');
const saved = () => Response.json({ id: 7 });
const refused = (code: string) => Response.json({ errors: { [code]: ['No'] } }, { status: 400 });

test.each([undefined, new File([], '')])('saves only the product without a photo', async (none) => {
	const { calls, location } = await save(none, [saved()], 'POST');
	expect(calls).toEqual(['POST /api/products']);
	expect(location).toBe('/producten/7?opgeslagen');
});

test('saves the product first, then the photo', async () => {
	const { calls, location } = await save(
		photo,
		[saved(), new Response(null, { status: 204 })],
		'POST'
	);
	expect(calls).toEqual(['POST /api/products', 'PUT /api/products/7/picture']);
	expect(location).toBe('/producten/7?opgeslagen');
});

test.each([
	[refused('PictureTooLarge'), 'PictureTooLarge'],
	[refused('PictureTypeInvalid'), 'PictureTypeInvalid'],
	[new Response(null, { status: 502 }), 'mislukt']
])('goes to the saved product when only the photo fails', async (answer, code) => {
	const { location } = await save(photo, [saved(), answer], 'POST');
	expect(location).toBe(`/producten/7?opgeslagen&foto=${code}`);
});

test('sends no photo when the product is refused', async () => {
	const { calls, result } = await save(photo, [refused('PriceInvalid')], 'PUT');
	expect(calls).toEqual(['PUT /api/products/7']);
	expect(result).toMatchObject({ status: 400, data: { errors: { price: 'Vul een prijs in.' } } });
});

test('sends no photo when the session expired', async () => {
	const { calls, location } = await save(photo, [new Response(null, { status: 401 })], 'POST');
	expect(calls).toHaveLength(1);
	expect(location).toMatch(/^\/inloggen/);
});
