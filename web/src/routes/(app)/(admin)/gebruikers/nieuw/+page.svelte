<script lang="ts">
	import UserForm from '../UserForm.svelte';
	import type { PageProps } from './$types';

	let { form }: PageProps = $props();
</script>

<svelte:head>
	<title>Nieuwe gebruiker · Tapp</title>
</svelte:head>

<UserForm values={form?.values} errors={form?.errors} />
