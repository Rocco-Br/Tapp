export const maxPictureBytes = 2 * 1024 * 1024;

const errors = new Map([
	['PictureTooLarge', 'Deze foto is te groot. Kies er een van hooguit 2 MB.'],
	['PictureTypeInvalid', 'Kies een jpg, png of webp.']
]);

export const pictureError = (code: string) =>
	errors.get(code) ?? 'De foto opslaan lukt nu niet. Probeer het opnieuw.';

export function fit(width: number, height: number, max = 1000) {
	const scale = Math.min(1, max / Math.max(width, height));
	return {
		width: Math.max(1, Math.round(width * scale)),
		height: Math.max(1, Math.round(height * scale))
	};
}

export async function shrink(file: File) {
	const url = URL.createObjectURL(file);
	try {
		// an <img> follows the EXIF rotation when drawn
		const image = new Image();
		image.src = url;
		await image.decode();
		const { width, height } = fit(image.naturalWidth, image.naturalHeight);
		const canvas = document.createElement('canvas');
		canvas.width = width;
		canvas.height = height;
		const context = canvas.getContext('2d')!;
		context.fillStyle = 'white';
		context.fillRect(0, 0, width, height);
		context.imageSmoothingQuality = 'high';
		context.drawImage(image, 0, 0, width, height);
		const blob = await new Promise<Blob | null>((resolve) =>
			canvas.toBlob(resolve, 'image/jpeg', 0.8)
		);
		const name = file.name.replace(/\.[^.]*$/, '') + '.jpg';
		return blob && new File([blob], name, { type: 'image/jpeg' });
	} catch {
		return null;
	} finally {
		URL.revokeObjectURL(url);
	}
}
