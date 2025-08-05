using System.Collections.Generic;
using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;

namespace MitLib.Infrastructure.Behavior
{
    public class GetScreenSizeBehavior
    {
        public static IEnumerable<GetScreenSizeBehavior> AllScreens()
        {
            foreach (Screen screen in System.Windows.Forms.Screen.AllScreens)
            {
                yield return new GetScreenSizeBehavior(screen);
            }
        }

        public static GetScreenSizeBehavior GetScreenFrom(Window window)
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(window);
            Screen screen = System.Windows.Forms.Screen.FromHandle(windowInteropHelper.Handle);
            GetScreenSizeBehavior wpfScreen = new GetScreenSizeBehavior(screen);
            return wpfScreen;
        }

        public static GetScreenSizeBehavior Primary
        {
            get { return new GetScreenSizeBehavior(System.Windows.Forms.Screen.PrimaryScreen); }
        }

        private readonly Screen screen;

        internal GetScreenSizeBehavior(System.Windows.Forms.Screen screen)
        {
            this.screen = screen;
        }

        public Rect DeviceBounds
        {
            get { return this.GetRect(this.screen.Bounds); }
        }

        public Rect WorkingArea
        {
            get { return this.GetRect(this.screen.WorkingArea); }
        }

        private Rect GetRect(Rectangle value)
        {
            return new Rect
            {
                X = value.X,
                Y = value.Y,
                Width = value.Width,
                Height = value.Height
            };
        }

        public bool IsPrimary
        {
            get { return this.screen.Primary; }
        }

        public string DeviceName
        {
            get { return this.screen.DeviceName; }
        }
    }
}