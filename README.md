# Smart Cart — Grocery Shopping List

Smart Cart is a desktop client-server application for creating grocery shopping lists from markets and exporting them in convenient formats.

## Main Features

- User registration, login, and Telegram account linking
- Product browsing, filtering, and search by market/category
- Shopping list creation, quantity editing, and item removal
- Total price, discount, and nutrition calculation
- Export to PDF, Email, and Telegram
- Telegram bot support for viewing and managing the shopping list
- Shopping list history with saved export snapshots
- Product and market image loading
- Data caching, polling, validation, and exception handling
- MongoDB backend with REST API architecture
- Swagger API documentation
- NUnit unit and API scenario tests

## Demo Video

Watch the application demonstration on YouTube:  
[Smart Cart — Demonstration Video](https://www.youtube.com/watch?v=6TtXK-N-eSA)

## Screenshots

<p align="center">
  <img width="760" alt="Markets Page" src="docs/screenshots/markets-page.png"/>
</p>

<p align="center">
  <img width="760" alt="Products Page" src="docs/screenshots/products-page-1.png"/>
</p>

<p align="center">
  <img width="760" alt="Shopping List Page" src="docs/screenshots/shopping-list-page.png"/>
</p>

<p align="center">
  <img width="760" alt="Export Page" src="docs/screenshots/export-page.png"/>
</p>

<p align="center">
  <img width="760" alt="Login Page" src="docs/screenshots/login-page.png"/>
</p>

## Technologies

- C#
- .NET Framework 4.7.2 WinForms client
- ASP.NET Core Web API
- MongoDB
- Swagger
- QuestPDF
- Telegram.Bot
- NUnit

## Solution Structure

- `SmartCart` — WinForms desktop client
- `ServerAPI` — ASP.NET Core Web API backend
- `SmartCart.NUnit.Tests` — client model tests
- `ServerAPI.NUnit.Tests` — API scenario tests

## Local Setup

1. Restore NuGet packages.
2. Configure environment variables:
   - `MongoDb__ConnectionString`
   - `SMARTCART_EMAIL_APP_PASSWORD`
   - `TelegramBotSettings__BotToken`
   - `TelegramBotSettings__IsEnabled`
3. Start `ServerAPI`.
4. Start `SmartCart`.

Default API URL used by the client:

```text
https://localhost:5001
```

## Configuration

The repository does not contain real secrets.

Use `ServerAPI/appsettings.Example.json` as a reference and provide real values through environment variables.

## Planned Improvements

- Visual admin panel
- Product and market details pages
- User profile editing
- Partner panel for adding products and markets
- Store rating system
- Password recovery by email
- Custom notification dialogs
- Better scaling support for 100% display scaling

## Project

Created: 04.07.2026