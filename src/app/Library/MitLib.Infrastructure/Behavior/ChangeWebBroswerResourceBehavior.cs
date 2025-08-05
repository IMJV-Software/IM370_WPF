using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;

namespace MitLib.Infrastructure.Behavior
{
    public class ChangeWebBroswerResourceBehavior
    {
        public static readonly DependencyProperty HtmProperty = DependencyProperty.RegisterAttached("Htm", typeof(Uri), typeof(ChangeWebBroswerResourceBehavior), new FrameworkPropertyMetadata(OnHtmChanged));

        [AttachedPropertyBrowsableForType(typeof(WebBrowser))]
        public static Uri GetHtm(WebBrowser d)
        {
            return (Uri)d.GetValue(HtmProperty);
        }

        public static void SetHtm(WebBrowser d, Uri value)
        {
            d.SetValue(HtmProperty, value);
        }

        private static void OnHtmChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            WebBrowser wb = d as WebBrowser;
            if (wb != null)
            {
                if (wb.Source != null)
                    DeleteUrlCacheEntry(wb.Source.ToString());

                wb.Source = e.NewValue as Uri;
            }
        }

        [DllImport("wininet.dll", SetLastError = true)]
        private static extern long DeleteUrlCacheEntry(string UrlName);
    }
}