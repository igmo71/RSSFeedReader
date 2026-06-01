# Quickstart: MVP RSS reader

## Purpose
This quickstart covers the initial setup and local run experience for the MVP RSS reader feature.

## Prerequisites

- .NET SDK installed (version compatible with ASP.NET Core and Blazor WebAssembly)
- A browser to open the frontend UI

## Local Run Steps

1. Open a terminal in the repository root.
2. Restore packages for the backend and frontend projects:

   ```powershell
   dotnet restore backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
   dotnet restore frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
   ```

3. Start the backend API:

   ```powershell
   dotnet run --project backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
   ```

4. Start the Blazor WebAssembly frontend in a separate terminal:

   ```powershell
   dotnet run --project frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
   ```

5. Open the browser at the frontend app URL shown in the terminal.
6. Add one or more feed URLs and verify they appear instantly in the subscription list.

## Verification

- Confirm the UI shows an empty-state message before any subscriptions are added.
- Confirm added URLs appear immediately in the list.
- Confirm the app does not attempt to fetch feed content for MVP.
