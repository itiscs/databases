using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppForBD.Helpers
{
    public static class DialogHelper
    {
        public static async Task ShowMessageAsync(XamlRoot xamlRoot, string title, string message)
        {
            var dialog = new ContentDialog
            {
                Title = title,
                Content = message,
                CloseButtonText = "ОК",
                XamlRoot = xamlRoot
            };
            await dialog.ShowAsync();
        }
    }
}
