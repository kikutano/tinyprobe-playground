# tinyprobe-playground

A fictional shop backend in C# (ASP.NET), written to try [tinyprobe](https://github.com/kikutano/tinyprobe) on: the endpoints of a real-looking API, to call one by one, to cover with workflows, and to let your AI write the tinyprobe project for.

It grows **one stage at a time** ([tinyprobe roadmap, M8](https://github.com/kikutano/tinyprobe/blob/main/ROADMAP.md)): each stage adds routes to the shop, an agent creates the tinyprobe project from the code, and the [tinyprobe app](https://github.com/kikutano/tinyprobe-app) is checked on it before the next stage.

## Try tinyprobe on it

1. **Start the shop** (needs the [.NET 10 SDK](https://dotnet.microsoft.com/download)):

   ```bash
   dotnet run --project src/Shop.Api
   ```

   It answers on http://localhost:5180, for example http://localhost:5180/products.

2. **Install tinyprobe** ([how](https://github.com/kikutano/tinyprobe#install)) and **ask your coding agent** (Claude Code, Copilot, Cursor, Codex...), in this folder:

   > This is my backend. Create the tinyprobe project for it: read `tinyprobe guide` first, then write the endpoints and the workflows in `tinyprobe/`, and check them with the tinyprobe MCP tools (or `tinyprobe inspect`, `call` and `run`) until every workflow passes. The backend runs on http://localhost:5180.

3. **Open the [tinyprobe app](https://github.com/kikutano/tinyprobe-app)** on this folder, pick an endpoint and send it.

No agent at hand? The [`reference`](https://github.com/kikutano/tinyprobe-playground/tree/reference) branch has the tinyprobe project we expect for the current stage.

## The shop, stage by stage

| Stage | Routes | Status |
|---|---|---|
| 1 | `GET /products`: the catalog | ✓ |
| 2 | `GET /products/{id}`, filters and pages in the query | ✓ |
| 3 | `POST /products`, with validation errors (`400`, `422`) | ✓ |
| 4 | Login and a bearer token | |
| 5 | `PUT`, `PATCH`, `DELETE`: the whole life of a product | |
| 6 | An API key, Basic auth, a session cookie | |
| 7 | Forms and an image upload | |
| 8 | An export that runs in the background, to poll | |
| 9 | Workflows built on all of the above | |

What to check at each stage, from a user's point of view: [docs/stages.md](docs/stages.md).

## The routes

### `GET /products`

The catalog, filtered and one page at a time, in an envelope that says how many products match in all:

```json
{
  "items": [
    { "id": 1, "name": "Ceramic mug", "category": "kitchen", "price": 12.5, "currency": "EUR", "stock": 40 }
  ],
  "total": 8,
  "page": 1,
  "pageSize": 20
}
```

Every query parameter is optional:

| Parameter | What it does |
|---|---|
| `category` | Only the products of a category: `kitchen`, `coffee`, `outdoor` (case does not matter). |
| `q` | Only the products whose name contains this text. |
| `minPrice`, `maxPrice` | A price range, both ends included. |
| `inStock` | `true`: only what is in stock; `false`: only what is sold out. |
| `page` | The page, from 1 (default 1). |
| `pageSize` | Products per page, from 1 to 50 (default 20). |

A page below 1, a page size outside 1–50 or a minimum price above the maximum answer `400` with the errors by field (`application/problem+json`): `{ "errors": { "pageSize": ["The page size goes from 1 to 50."] } }`. A value that is not a number, or not `true` or `false` for `inStock` (`page=abc`), answers `400` with a problem body too.

### `GET /products/{id}`

One product, or `404` with a problem body (`application/problem+json`, RFC 9457):

```json
{ "title": "Product not found", "status": 404, "detail": "No product has the id 99." }
```

An id that is not a number (`/products/abc`) answers `404` with a problem body too.

### `POST /products`

A new product, at the end of the catalog with the next id. `name`, `category` and `price` are required; `currency` and `stock` are optional (`EUR` and `0`):

```json
{ "name": "Moka pot, 3 cups", "category": "kitchen", "price": 29.9, "stock": 5 }
```

It answers `201` with the product and its `Location` (`/products/9`). Values that break the rules answer `422` with the errors by field (`application/problem+json`): `{ "errors": { "category": ["The category is one of kitchen, coffee, outdoor."] } }`.

| Field | Rule |
|---|---|
| `name` | Required, at most 100 characters (spaces around it are trimmed). |
| `category` | Required: `kitchen`, `coffee` or `outdoor` (case does not matter). |
| `price` | Required, above 0, at most two decimals. |
| `currency` | `EUR`, the only currency of the shop. |
| `stock` | 0 or more. |

A body that is not JSON, or a value of the wrong type (`"price": "cheap"`, `"stock": 1.5`), answers `400` with a problem body.

The data is in memory: every start begins from the same eight products, and a product added lasts until the shop stops.

## Development

```bash
dotnet test        # the shop's own tests
```

The code is plain ASP.NET minimal API, one folder per resource (`src/Shop.Api/Products/`), so an agent reads it the way it would read a real backend.

## License

[MIT](LICENSE): copy what you like.
