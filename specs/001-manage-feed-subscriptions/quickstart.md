# Phase 1 Quickstart

## Prerequisites

- .NET 9 SDK
- Backend and frontend projects created according to the implementation plan
- Backend and frontend ports and API base address configured consistently

## Start the application

1. Start the backend API:

   ```powershell
   dotnet run --project backend/RSSFeedReader.Api
   ```

2. Start the Blazor frontend in a separate terminal:

   ```powershell
   dotnet run --project frontend/RSSFeedReader.UI
   ```

3. Open the frontend URL reported by Blazor.

## MVP validation

1. Open the subscription page with an empty in-memory list.
2. Confirm an empty state is displayed.
3. Submit an address and confirm it appears without a page refresh.
4. Submit whitespace-padded copies of the address and confirm they are treated as duplicates.
5. Submit an empty address and malformed address; confirm the list is unchanged and a clear
   validation message is shown.
6. Stop and restart the backend, then confirm the subscription list is empty.

## Read-only scope checks

- Confirm there is no feed fetch or feed-item request in the MVP.
- Confirm only subscription add/list operations are exposed.
- Confirm CORS allows the configured frontend origin and browser console has no connection errors.
- Confirm backend startup, frontend loading, API connectivity, and routing cleanup checks pass.

For request/response shapes, see [subscriptions-openapi.yaml](./contracts/subscriptions-openapi.yaml).
For stored fields and validation, see [data-model.md](./data-model.md).
