using System;
﻿using System.Configuration;
using System.Data;
using System.Windows;
using XiaoQiaoWealthJourney.Helpers;

namespace XiaoQiaoWealthJourney;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        // 生成占位图像
        ImageHelper.GeneratePlaceholderImages();
    }
}