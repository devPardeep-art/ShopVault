using Microsoft.Extensions.Logging;
using ShopVault.Services;
using ShopVault.ViewModels;
using ShopVault.Views;

namespace ShopVault
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-SemiBold.ttf", "OpenSansSemiBold");
                });

            // Services — registered against interfaces so ViewModels stay decoupled
            builder.Services.AddSingleton<HttpClient>();
            builder.Services.AddSingleton<IProductService, ProductService>();
            builder.Services.AddSingleton<IFavouritesService, FavouritesService>();

            // ViewModels — singleton preserves state, transient gives fresh instance per screen
            builder.Services.AddSingleton<ProductListViewModel>();
            builder.Services.AddTransient<ProductDetailViewModel>();
            builder.Services.AddSingleton<FavouritesViewModel>();

            // Pages
            builder.Services.AddSingleton<ProductListPage>();
            builder.Services.AddTransient<ProductDetailPage>();
            builder.Services.AddSingleton<FavouritesPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}
