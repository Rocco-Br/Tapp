<script lang="ts">
	import { onMount } from 'svelte';
	import { afterNavigate } from '$app/navigation';
	import Drink from '#lib/components/Drink.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import ProductImage from '#lib/components/ProductImage.svelte';
	import { categoryLook } from '#lib/menu.js';
	import { maxPictureBytes, pictureError, shrink } from './picture.js';

	let {
		pictureId,
		category,
		error,
		busy = $bindable()
	}: { pictureId: string | null; category: string; error?: string; busy: boolean } = $props();

	const id = $props.id();
	let input: HTMLInputElement;
	let message = $derived(error);
	let fileName = $state('');
	let preview = $state<string>();
	let latest = 0;

	async function choose() {
		const choice = ++latest;
		const file = input.files?.[0];
		message = undefined;
		preview = undefined;
		fileName = file?.name ?? '';
		busy = Boolean(file);
		if (!file) return;

		const small = await shrink(file);
		if (choice !== latest) return;
		busy = false;
		if (small) {
			const files = new DataTransfer();
			files.items.add(small);
			input.files = files.files;
			preview = URL.createObjectURL(small);
		} else if (file.size > maxPictureBytes) {
			input.value = '';
			fileName = '';
			message = pictureError('PictureTooLarge');
		}
	}

	onMount(() => {
		if (input.files?.length) void choose();
		return () => void latest++;
	});

	afterNavigate(() => {
		if (error) input.focus();
	});

	$effect(() => {
		const url = preview;
		return () => url && URL.revokeObjectURL(url);
	});
</script>

<fieldset>
	<legend>Foto</legend>
	<div class={preview || pictureId ? 'photo' : 'empty'}>
		{#if preview}
			<img src={preview} alt="" />
		{:else if pictureId}
			<ProductImage {pictureId} {category} />
		{:else}
			<Drink name={categoryLook(category).drink} stroke={3.4} />
			<p>Nog geen foto. Gasten zien dan deze tekening.</p>
		{/if}
		<div class="pick">
			<input
				bind:this={input}
				{id}
				type="file"
				name="picture"
				accept="image/jpeg,image/png,image/webp"
				aria-invalid={message ? 'true' : undefined}
				aria-describedby={message ? `${id}-error ${id}-hint` : `${id}-hint`}
				onchange={choose}
			/>
			<label for={id}>
				<svg
					width="22"
					height="22"
					viewBox="0 0 24 24"
					fill="none"
					stroke="currentColor"
					stroke-width="2.2"
					stroke-linecap="round"
					stroke-linejoin="round"
					aria-hidden="true"
				>
					<path
						d="M4 8h3.5L9 5.5h6L16.5 8H20v11.5H4zM8.5 13.5a3.5 3.5 0 1 0 7 0a3.5 3.5 0 1 0 -7 0"
					/>
				</svg>
				{preview || pictureId ? 'Andere foto' : 'Kies een foto'}
			</label>
		</div>
	</div>
	<p class="file" role="status">{fileName}</p>
	{#if message}
		<p class="error" id="{id}-error" role="alert"><Icon name="alert" size={16} />{message}</p>
	{/if}
	<p class="hint muted" id="{id}-hint">Jpg, png of webp, hooguit 2 MB.</p>
</fieldset>

<style>
	fieldset {
		min-width: 0;
		margin: 0;
		padding: 0;
		border: 0;
	}

	legend {
		margin-bottom: 0.5rem;
		padding: 0;
		font-size: var(--size-label);
		font-weight: 800;
	}

	p {
		margin: 0;
	}

	.photo,
	.empty {
		position: relative;
		border-radius: 1.5rem;
	}

	.photo {
		height: 18.75rem;
		overflow: hidden;
	}

	img {
		display: block;
		width: 100%;
		height: 100%;
		object-fit: cover;
	}

	.empty {
		display: grid;
		grid-template-columns: auto minmax(0, 1fr);
		align-content: center;
		gap: 0.625rem 1.125rem;
		padding: 1.25rem;
		background: var(--color-sunken);
		font-size: var(--size-small);
	}

	.empty > :global(svg) {
		grid-row: span 2;
		align-self: center;
	}

	.empty p {
		align-self: end;
	}

	.pick {
		position: relative;
		justify-self: start;
	}

	.photo .pick {
		position: absolute;
		right: 0.75rem;
		bottom: 0.75rem;
	}

	input {
		position: absolute;
		width: 1px;
		height: 1px;
		overflow: hidden;
		clip-path: inset(50%);
	}

	label {
		display: flex;
		align-items: center;
		gap: 0.5rem;
		min-height: 3rem;
		padding: 0 1.125rem 0 0.875rem;
		border-radius: var(--radius-button);
		background: var(--color-primary);
		color: var(--color-on-primary);
		font-size: var(--size-body);
		font-weight: 800;
		cursor: pointer;
	}

	.photo label {
		background: var(--color-surface);
		color: var(--color-text);
	}

	input:focus-visible + label {
		outline: 3px solid var(--color-focus);
		outline-offset: 2px;
	}

	.photo input:focus-visible + label {
		outline-offset: -3px;
	}

	.file:not(:empty),
	.error,
	.hint {
		margin-top: 0.5rem;
	}

	.file,
	.hint {
		font-size: var(--size-label);
		overflow-wrap: anywhere;
	}

	.error {
		display: flex;
		align-items: center;
		gap: 0.375rem;
		color: var(--color-error);
		font-size: var(--size-label);
		font-weight: 700;
	}

	.error :global(svg) {
		flex: none;
	}

	@media (scripting: none) {
		.pick {
			max-width: calc(100% - 1.5rem);
			padding: 0.5rem;
			border-radius: var(--radius-button);
			background: var(--color-surface);
		}

		input {
			position: static;
			width: 100%;
			height: 2.75rem;
			clip-path: none;
		}
	}
</style>
