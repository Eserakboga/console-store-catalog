# Console Store Catalog

A C# console exercise that lists products with their prices and searches the catalog by product name. Products and prices are stored in two-dimensional arrays.

## Run locally

Install the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0). It includes the C# compiler and the `dotnet` CLI.

Open a terminal in the project folder containing `StoreCatalog.csproj`, then run:

```sh
dotnet run
```

If you are cloning the repository first, use:

```sh
git clone https://github.com/Eserakboga/console-store-catalog.git
cd console-store-catalog
dotnet run
```

Choose 1 to list products, 2 to search, or 3 to exit. Prompts are in Turkish.

## Screenshots

### Product search

![Product search results](screenshots/product-search.png)

### Product list

![Products and prices](screenshots/product-list.png)

## Implementation

The application uses nested loops, a switch statement and multidimensional arrays. The exit option in this published copy returns from the program.
