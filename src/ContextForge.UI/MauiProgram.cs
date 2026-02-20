// Copyright (c) 2026 PlainSight Labs
// SPDX-License-Identifier: Apache-2.0

namespace ContextForge.UI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("PlayfairDisplay-Regular.ttf", "CfDisplay");
                fonts.AddFont("PlayfairDisplay-Medium.ttf",  "CfDisplayMedium");
                fonts.AddFont("PlayfairDisplay-Italic.ttf",  "CfDisplayItalic");
                fonts.AddFont("Spectral-Light.ttf",          "CfBodyLight");
                fonts.AddFont("Spectral-Regular.ttf",        "CfBody");
                fonts.AddFont("Spectral-Medium.ttf",         "CfBodyMedium");
                fonts.AddFont("Spectral-Italic.ttf",         "CfBodyItalic");
                fonts.AddFont("JetBrainsMono-Light.ttf",     "CfMonoLight");
                fonts.AddFont("JetBrainsMono-Regular.ttf",   "CfMono");
                fonts.AddFont("JetBrainsMono-Medium.ttf",    "CfMonoMedium");
            });

        return builder.Build();
    }
}
