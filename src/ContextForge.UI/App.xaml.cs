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
        return new Window(new MainPage())
        {
            Title = "",
            Width = 1280,
            Height = 800,
            MinimumWidth = 1024,
            MinimumHeight = 640
        };
    }

#if MACCATALYST
    protected override void OnStart()
    {
        base.OnStart();

        // OnStart fires after UIApplicationDelegate.ApplicationDidBecomeActive,
        // at which point ConnectedScenes contains the real UIWindowScene
        // (not _UIPlaceholderWindowScene). Hiding TitleVisibility here removes
        // the native title text while leaving the traffic-light buttons in place.
        foreach (var scene in UIKit.UIApplication.SharedApplication.ConnectedScenes)
        {
            if (scene is UIKit.UIWindowScene windowScene &&
                windowScene.Titlebar is { } titlebar)
            {
                titlebar.TitleVisibility = UIKit.UITitlebarTitleVisibility.Hidden;
                return;
            }
        }
    }
#endif
}
