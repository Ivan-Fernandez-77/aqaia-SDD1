import { readFileSync } from "node:fs";
import { describe, expect, it } from "vitest";

describe("Phase 3 application shell", () => {
  it("does not expose registration mutation controls", () => {
    const source = readFileSync(new URL("./main.tsx", import.meta.url), "utf8");

    expect(source).not.toContain("create registration");
    expect(source).not.toContain("delete registration");
    expect(source).not.toContain("edit registration");
  });
});
