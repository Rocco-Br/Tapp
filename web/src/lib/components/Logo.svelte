<script lang="ts">
	let { big = false }: { big?: boolean } = $props();
</script>

<span class="logo" class:big>
	<span class="mark" aria-hidden="true">t</span>
	{#if !big}<span class="name">tapp</span>{/if}
</span>

<style>
	.logo {
		display: inline-flex;
		align-items: center;
		gap: 0.5rem;
		font-size: 1.25rem;
		font-weight: 700;
	}

	.mark {
		display: grid;
		place-items: center;
		width: 1.75rem;
		height: 1.75rem;
		border-radius: 0.5rem;
		background: var(--color-primary);
		color: var(--color-on-primary);
		font-size: 1.125rem;
		font-weight: 800;
	}

	.big .mark {
		width: 4.5rem;
		height: 4.5rem;
		border-radius: 1.25rem;
		font-size: 2.75rem;
	}
</style>
