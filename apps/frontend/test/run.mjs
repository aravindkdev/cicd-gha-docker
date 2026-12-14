import { run } from "node:test";
import { spec } from "node:test/reporters";

const tests = run({
  globPatterns: ["test/*.test.mjs"],
  isolation: "none",
  timeout: 30_000,
  testNamePatterns: process.argv[2],
});

tests.on("test:summary", ({ file, counts, success }) => {
  if (file) return;
  if (counts.passed === 0) console.error("No frontend tests passed.");
  if (!success || counts.passed === 0) process.exitCode = 1;
});

tests.compose(spec).pipe(process.stdout);
