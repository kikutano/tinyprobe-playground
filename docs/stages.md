# Stages

What to check at each stage, from a user's point of view, before the next one. A stage is done when:

1. the shop has the stage's routes, with tests;
2. an agent creates (or updates) the tinyprobe project from the shop's code, with the tinyprobe MCP and guide, until `tinyprobe run` passes; its tokens are recorded for the benchmark ([roadmap M9-1](https://github.com/kikutano/tinyprobe/blob/main/ROADMAP.md));
3. the tinyprobe app does what the list below says, checked by hand and in a browser;
4. the [`reference`](https://github.com/kikutano/tinyprobe-playground/tree/reference) branch has the tinyprobe project we expect.

## Stage 1: one endpoint

The shop: `GET /products`.

- [ ] Start the shop: `dotnet run --project src/Shop.Api`.
- [ ] An agent, given the prompt of the README, creates `tinyprobe/` with an API file for the shop, an environment with `baseUrl: http://localhost:5180`, and a workflow that checks the catalog; `tinyprobe run tinyprobe/workflows -e tinyprobe/env.local.yaml` passes.
- [ ] Open the tinyprobe app on this folder: the shop's endpoint is the first thing you see, not a workflow.
- [ ] Pick the endpoint and send it: the response shows the status (`200`), the time, the size and the body, formatted.
- [ ] Without any tinyprobe file yet, the app tells you to let your AI create the project, with the prompt and the MCP setup to copy.
