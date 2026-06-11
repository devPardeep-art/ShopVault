# ShopVault — .NET MAUI Product Catalogue

A cross-platform mobile app (Android & iOS) built with .NET MAUI.

## Architecture

```
ShopVault/
├── Models/             # Plain data classes — Product, FavouriteItem
├── Services/           # Business logic behind interfaces
│   ├── IProductService / ProductService    — FakeStore API + cache
│   └── IFavouritesService / FavouritesService — MAUI Preferences storage
├── ViewModels/         # MVVM — all state and commands live here
│   ├── BaseViewModel   — INotifyPropertyChanged + RelayCommand
│   ├── ProductListViewModel
│   ├── ProductDetailViewModel
│   └── FavouritesViewModel
├── Views/              # XAML pages — bind to ViewModels, no logic
├── Helpers/            # Value converters
└── MauiProgram.cs      # Dependency injection registration
```

## Key design decisions

- **MVVM** — Views contain zero business logic, bind to ViewModels only
- **Interface-driven services** — ViewModels depend on IProductService not the concrete class
- **In-memory caching** — products cached after first fetch, filtering runs locally
- **Dependency injection** — everything registered in MauiProgram.cs

## Features

- Browse 20 products from FakeStore API
- Search and category filter
- Product detail screen
- Favourites persisted locally via MAUI Preferences
- Pull to refresh
- Animations on page transitions

## Setup

1. Open in Visual Studio 2022
2. Install .NET MAUI workload: `dotnet workload install maui`
3. Run on Android emulator — no API keys needed
