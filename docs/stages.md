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

## Stage 2: path and query parameters

The shop: `GET /products/{id}`, and filters (`category`, `q`, `minPrice`, `maxPrice`, `inStock`) and pages (`page`, `pageSize`) on `GET /products`.

- [ ] An agent updates the tinyprobe project of stage 1 for the new routes (the "end of a pull request" case): `get_product` with `id` declared as a required param, the query parameters of `list_products`, and workflow steps for a filter, a page, a product, a missing product (`404`) and a page size that is refused (`400`); `tinyprobe run` passes.
- [ ] In the app, an endpoint's values are grouped as **Path** and **Query**; a query parameter left empty is not sent.
- [ ] The line under the URL shows the request as it will be sent, query included, as you type: `Sends http://localhost:5180/products?category=coffee&pageSize=2`.
- [ ] A path value left empty is required: Send says so instead of sending `/products/${id}`.
- [ ] The values typed stay when you open another endpoint and come back, and when the window comes back to the front; **Clear the values** empties them.
- [ ] A `404` and a `400` show their status in color and their problem body formatted.

