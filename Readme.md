# FruitStore

## Description

FruitStore is an ASP.NET Core web application that manages a catalogue of fruit and their stock status.
The application is built with .NET 8 and combines a Blazor Server user interface with an ASP.NET Core
Web API and Entity Framework Core data access. The home page lists every fruit in the catalogue and links
to a detail page for each item, and the REST API under `/api/fruit` exposes the same data for client
applications. Fruits are seeded into the data store at model creation time, so the application runs with a
ready-made catalogue and no external database is required.

## Project Structure

- FruitStore.sln
- FruitStore.csproj
- Program.cs
- Components
  - App.razor
  - Routes.razor
  - _Imports.razor
  - Layout
    - MainLayout.razor
    - NavMenu.razor
  - Pages
    - Home.razor
    - Fruit.razor
    - Error.razor
- Controllers
  - FruitController.cs
- Models
  - Fruit.cs
  - FruitContext.cs
- Properties
  - launchSettings.json
- wwwroot
  - app.css
  - favicon.png
  - bootstrap
    - bootstrap.min.css
- appsettings.json
- appsettings.Development.json
- FruitStore.http

## Key Classes and Interfaces

- **Fruit** (`FruitStore.Models`) — the data model for a single fruit. Properties: `Id`, `Name`,
  `Description`, `Instock`, `Price`, `Origin`.
- **FruitContext** — the Entity Framework Core `DbContext` for the application. Exposes
  `DbSet<Fruit> Fruits` and seeds the catalogue in `OnModelCreating` with `HasData`.
- **FruitController** (`FruitStore.Controllers`) — the Web API controller routed at `api/fruit`. Actions:
  `GetFruits`, `GetFruit(int id)`, `PutFruit(int id, Fruit fruit)`, `PostFruit(Fruit fruit)`,
  `DeleteFruit(int id)`; helper: `FruitExists(int id)`.
- **Home** (`FruitStore.Components.Pages`) — the Blazor page that requests `api/fruit` and renders the
  list of fruit.
- **MainLayout** / **NavMenu** (`FruitStore.Components.Layout`) — the Blazor layout and navigation.

## Usage

1. Restore and run the application:

   ```
   dotnet run
   ```

2. Open the home page at `http://localhost:5112/` to browse the fruit catalogue.
3. The REST API is available at `http://localhost:5112/api/fruit`:
   - `GET /api/fruit` returns every fruit.
   - `GET /api/fruit/{id}` returns one fruit. An unknown id returns `No fruit with this id`.
   - `POST /api/fruit` adds a fruit.
   - `PUT /api/fruit/{id}` updates a fruit.
   - `DELETE /api/fruit/{id}` deletes a fruit.
4. The OpenAPI document and Swagger UI are available at `http://localhost:5112/swagger`.
5. Run the unit tests with:

   ```
   dotnet test
   ```

## Dependencies

- Microsoft.AspNetCore.WebApi.Client 6.0.0
- Microsoft.EntityFrameworkCore.Design 8.0.3
- Microsoft.EntityFrameworkCore.InMemory 8.0.10
- Microsoft.EntityFrameworkCore.SqlServer 8.0.3
- Microsoft.EntityFrameworkCore.Tools 8.0.3
- Microsoft.VisualStudio.Web.CodeGeneration.Design 8.0.2
- Swashbuckle.AspNetCore 6.4.0
- Moq 4.20.70
- coverlet.collector 6.0.0
- Microsoft.NET.Test.Sdk 17.8.0
- xunit 2.5.3
- xunit.runner.visualstudio 2.5.3

## License

This project is provided for training and demonstration purposes. It is licensed under the MIT License.
