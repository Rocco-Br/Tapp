/** @type {import('vitest/runtime').Environment} */
export default {
	name: 'client',
	viteEnvironment: 'client',
	setup: () => ({ teardown() {} })
};
