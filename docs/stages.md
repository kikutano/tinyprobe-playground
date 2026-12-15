# Stages

What to check at each stage, from a user's point of view, before the next one. A stage is done when:

1. the shop has the stage's routes, with tests;
2. an agent creates (or updates) the tinyprobe project from the shop's code, with the tinyprobe MCP and guide, until `tinyprobe run` passes; its tokens are recorded for the benchmark ([roadmap M9-1](https://github.com/kikutano/tinyprobe/blob/main/ROADMAP.md));
3. the tinyprobe app does what the list below says, checked by hand and in a browser;
4. the [`reference`](https://github.com/kikutano/tinyprobe-playground/tree/reference) branch has the tinyprobe project we expect.

## Stage 1: one endpoint

The shop: `GET /products`.

- [x] Start the shop: `dotnet run --project src/Shop.Api`.
- [x] An agent, given the prompt of the README, creates `tinyprobe/` with an API file for the shop, an environment with `baseUrl: http://localhost:5180`, and a workflow that checks the catalog; `tinyprobe run tinyprobe/workflows -e tinyprobe/env.local.yaml` passes.
- [x] Open the tinyprobe app on this folder: the shop's endpoint is the first thing you see, not a workflow.
- [x] Pick the endpoint and send it: the response shows the status (`200`), the time, the size and the body, formatted.
- [x] Without any tinyprobe file yet, the app tells you to let your AI create the project, with the prompt and the MCP setup to copy.

## Stage 2: path and query parameters

The shop: `GET /products/{id}`, and filters (`category`, `q`, `minPrice`, `maxPrice`, `inStock`) and pages (`page`, `pageSize`) on `GET /products`.

- [x] An agent updates the tinyprobe project of stage 1 for the new routes (the "end of a pull request" case): `get_product` with `id` declared as a required param, the query parameters of `list_products`, and workflow steps for a filter, a page, a product, a missing product (`404`) and a page size that is refused (`400`); `tinyprobe run` passes.
- [x] In the app, an endpoint's values are grouped as **Path** and **Query**; a query parameter left empty is not sent.
- [x] The line under the URL shows the request as it will be sent, query included, as you type: `Sends http://localhost:5180/products?category=coffee&pageSize=2`.
- [x] A path value left empty is required: Send says so instead of sending `/products/${id}`.
- [x] The values typed stay when you open another endpoint and come back, and when the window comes back to the front; **Clear the values** empties them.
- [x] A `404` and a `400` show their status in color and their problem body formatted.


## Stage 3: a body and validation errors

The shop: `POST /products`, which answers `201` with a `Location`, `422` with the errors by field for values that break the rules, and `400` for a body that is not JSON or a value of the wrong type.

- [x] An agent updates the tinyprobe project of stage 2 for the new route: `create_product` with its fields declared as params, and workflow steps for a product created and read back by the id it saved, values that are refused (`422`, with the field in error) and a value of the wrong type (`400`). The workflows that count products tolerate the ones created, since the shop cannot delete one yet: `tinyprobe run` passes twice in a row against the same shop.
- [ ] In the app, `create_product` shows its body values as a group of their own, **Body**, next to Path and Query: the required ones (`name`, `category`, `price`) are marked, and the ones with a default show it (`currency: EUR`, `stock: 0`).
- [ ] Under the values, the body shows as it will be sent, as you type: `{ "name": "Moka pot", "category": "kitchen", "price": 29.9, "currency": "EUR", "stock": 0 }`. A number stays a number (`29.9`, not `"29.9"`), and a text that looks like one stays text when it is quoted.
- [ ] A required body value left empty: Send says so instead of sending `"name": "${name}"`.
- [ ] A `201` shows its status, the `Location` header (`/products/9`) and the product created.
- [ ] A `422` reads easily: each field in error with its message (`category`: The category is one of kitchen, coffee, outdoor.), before the raw body.
- [ ] A `400` (`"price": "cheap"`) shows its status and the problem's title and detail first; the long `exception` of a backend in Development is folded, not in the way.
- [ ] The body values typed stay like the path and query values when you open another endpoint and come back; **Clear the values** empties them too.
