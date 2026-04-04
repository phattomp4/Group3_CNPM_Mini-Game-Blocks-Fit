using Microsoft.Extensions.Logging;
// Thêm các namespace này sau khi đã tạo file ở các bước sau
// using BlocksFitGame.ViewModels;
// using BlocksFitGame.Views;
// using BlocksFitGame.Services;

namespace BlocksFitGame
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
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    // Gợi ý: Sau này Ngọc Chúc có Font Pixel Art thì đăng ký thêm ở đây
                });

            // ==========================================
            // ĐĂNG KÝ DEPENDENCY INJECTION (DI)
            // ==========================================

            // 1. Đăng ký Services (Xử lý dữ liệu, file, API...)
            // builder.Services.AddSingleton<LevelLoader>();
            // builder.Services.AddSingleton<ScoreService>();

            // 2. Đăng ký ViewModels (Logic điều khiển)
            // Dùng AddTransient để mỗi lần gọi là tạo mới 1 bản (phù hợp cho Game)
            // builder.Services.AddTransient<MainMenuViewModel>();
            // builder.Services.AddTransient<LevelSelectViewModel>();
            // builder.Services.AddTransient<GameViewModel>();

            // 3. Đăng ký Views (Giao diện)
            // builder.Services.AddTransient<MainMenuPage>();
            // builder.Services.AddTransient<LevelSelectPage>();
            // builder.Services.AddTransient<GamePage>();

    #if DEBUG
            builder.Logging.AddDebug();
    #endif

            return builder.Build();
        }
    }
}