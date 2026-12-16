<script lang="ts">
	let { big = false }: { big?: boolean } = $props();
</script>

{#snippet icon()}
	<rect width="32" height="32" rx="7.5" fill="#111111" />
	<g transform="translate(16 16) scale(1.12) translate(-16 -16.5)">
		<path fill="#ef9f27" d="M9.5 13H22.5L21 25Q20.85 26.5 19.4 26.5H12.6Q11.15 26.5 11 25Z" />
		<circle cx="14" cy="21" r="0.9" fill="#fac775" />
		<circle cx="17.6" cy="23.4" r="0.7" fill="#fac775" />
		<circle cx="17" cy="18.4" r="0.6" fill="#fac775" />
		<g fill="#ffffff">
			<circle cx="11.6" cy="12.4" r="3" />
			<circle cx="16" cy="10.6" r="3.8" />
			<circle cx="20.4" cy="12.4" r="3" />
			<rect x="9.4" y="12" width="13.2" height="2.6" rx="1.2" />
			<rect x="10.2" y="13" width="2.2" height="4.6" rx="1.1" />
		</g>
	</g>
{/snippet}

{#snippet word()}
	<g
		fill="none"
		stroke="currentColor"
		stroke-width="5"
		stroke-linecap="round"
		stroke-linejoin="round"
	>
		<path d="M5 3V22Q5 28 11 28M0 11H11" />
		<circle cx="27" cy="19" r="9" />
		<path d="M36 10V28M45 10V38M72 10V38" />
		<circle cx="54" cy="19" r="9" />
		<circle cx="81" cy="19" r="9" />
	</g>
{/snippet}

{#if big}
	<span class="stack" role="img" aria-label="tapp">
		<svg class="mark" viewBox="0 0 32 32" aria-hidden="true">{@render icon()}</svg>
		<svg class="word" viewBox="-3 0 99 41" aria-hidden="true">{@render word()}</svg>
	</span>
{:else}
	<svg class="lockup" role="img" aria-label="tapp" viewBox="0 0 161 50">
		<svg width="48" height="48" viewBox="0 0 32 32">{@render icon()}</svg>
		<svg x="62" y="8.5" width="99" height="41" viewBox="-3 0 99 41">{@render word()}</svg>
	</svg>
{/if}

<style>
	.stack {
		display: grid;
		justify-items: center;
		gap: 1rem;
	}

	.mark {
		display: block;
		width: 4.5rem;
		height: 4.5rem;
	}

	.word {
		display: block;
		height: 2.5rem;
	}

	.lockup {
		display: block;
		height: 1.8rem;
	}
</style>
