import assert from "node:assert/strict";
import { spawn } from "node:child_process";
import { once } from "node:events";
import { createInterface } from "node:readline";
import { after, before, test } from "node:test";

const port = process.env.FRONTEND_TEST_PORT ?? "3100";
const base = `http://127.0.0.1:${port}`;
let server;

before(async () => {
  server = spawn(process.execPath, [".next/standalone/apps/frontend/server.js"], {
    env: { ...process.env, HOSTNAME: "127.0.0.1", PORT: port },
    stdio: ["ignore", "pipe", "inherit"],
  });

  const output = createInterface({ input: server.stdout });
  for await (const line of output) {
    if (line.includes("Ready in")) return;
  }
  assert.fail("Next.js exited before it became ready. Run the frontend build before testing.");
});

after(async () => {
  if (server?.exitCode === null && server.signalCode === null) {
    const stopped = once(server, "exit");
    server.kill();
    await stopped;
  }
});

test("home page renders its existing navigation", async () => {
  const response = await fetch(base, { signal: AbortSignal.timeout(5000) });
  assert.equal(response.status, 200);
  const html = await response.text();
  assert.match(html, /alt="Next\.js logo"/);
  assert.match(html, /href="https:\/\/nextjs\.org\/docs\?[^"]*"/);
  assert.match(html, />Read our docs</);
});

test("unknown routes return 404", async () => {
  const response = await fetch(`${base}/missing-test-route`, { signal: AbortSignal.timeout(5000) });
  assert.equal(response.status, 404);
  await response.body.cancel();
});
