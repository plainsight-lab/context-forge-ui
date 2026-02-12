// Copyright (c) 2026 PlainSight Labs
// SPDX-License-Identifier: Apache-2.0

using Microsoft.UI.Xaml;

namespace ContextForge.UI.WinUI;

public partial class App : MauiWinUIApplication
{
    public App()
    {
        this.InitializeComponent();
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
