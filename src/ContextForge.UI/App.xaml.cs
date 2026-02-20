// Copyright (c) 2026 PlainSight Labs
// SPDX-License-Identifier: Apache-2.0

namespace ContextForge.UI;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Brand colour tokens (mirrored from Resources/Styles/Colors.xaml —
        // hex values are used directly here because TitleBar is constructed
        // in C# before the XAML resource dictionary is available to this scope).
        var cfSurface1    = Color.FromArgb("#EDE8DC");
        var cfInkPrimary  = Color.FromArgb("#1A1612");
        var cfInkMuted    = Color.FromArgb("#8A8070");
        var cfVerdant     = Color.FromArgb("#3D5A3E");

        var titleBar = new TitleBar
        {
            BackgroundColor = cfSurface1,
            HeightRequest   = 44,

            // Left of traffic lights (Mac) / left of caption buttons (Windows):
            // registration symbol + wordmark + session ID
            LeadingContent = new HorizontalStackLayout
            {
                VerticalOptions = LayoutOptions.Center,
                Spacing = 10,
                Children =
                {
                    new Image
                    {
                        Source          = "cf_symbol.png",
                        WidthRequest    = 18,
                        HeightRequest   = 18,
                        VerticalOptions = LayoutOptions.Center
                    },
                    new Label
                    {
                        Text            = "Context\u2011Forge",  // non-breaking hyphen
                        FontFamily      = "CfDisplayMedium",
                        FontSize        = 15,
                        TextColor       = cfInkPrimary,
                        VerticalOptions = LayoutOptions.Center
                    },
                    new Label
                    {
                        Text            = "session · cf-a4f9b2 · 2026-02-19",
                        FontFamily      = "CfMono",
                        FontSize        = 11,
                        TextColor       = cfInkMuted,
                        VerticalOptions = LayoutOptions.Center
                    }
                }
            },

            // Right of drag region / left of caption buttons (Windows):
            // status indicator
            TrailingContent = new HorizontalStackLayout
            {
                VerticalOptions = LayoutOptions.Center,
                Spacing = 6,
                Children =
                {
                    new BoxView
                    {
                        WidthRequest    = 6,
                        HeightRequest   = 6,
                        CornerRadius    = 3,
                        Color           = cfVerdant,
                        VerticalOptions = LayoutOptions.Center
                    },
                    new Label
                    {
                        Text            = "ready",
                        FontFamily      = "CfMono",
                        FontSize        = 11,
                        TextColor       = cfInkMuted,
                        VerticalOptions = LayoutOptions.Center
                    }
                }
            }
        };

        return new Window(new MainPage())
        {
            Title         = "",
            Width         = 1280,
            Height        = 800,
            MinimumWidth  = 1024,
            MinimumHeight = 640,
            TitleBar      = titleBar
        };
    }
}
