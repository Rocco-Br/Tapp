<script lang="ts">
	import UserForm from '../UserForm.svelte';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
</script>

<svelte:head>
	<title>{data.selected.username} · Gebruikers · Tapp</title>
</svelte:head>

{#key data.selected.id}
	<UserForm
		user={data.selected}
		values={form?.values}
		self={data.self}
		saved={data.saved}
		passwordSet={form?.passwordSet}
		errors={form?.errors}
	/>
{/key}
