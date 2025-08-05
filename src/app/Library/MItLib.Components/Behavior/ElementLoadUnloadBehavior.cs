using System.Windows;
using System.Windows.Input;

namespace MitLib.Components.Behavior
{
    public class ElementLoadUnloadBehavior
    {
        #region LoadedCommand Behaviour

        /// <summary>
        /// LoadedCommand
        /// </summary>
        public static DependencyProperty LoadedCommandProperty
        = DependencyProperty.RegisterAttached(
             "LoadedCommand",
             typeof(ICommand),
             typeof(ElementLoadUnloadBehavior),
             new PropertyMetadata(null, OnLoadedCommandChanged));

        private static void OnLoadedCommandChanged
             (DependencyObject depObj, DependencyPropertyChangedEventArgs e)
        {
            var frameworkElement = depObj as FrameworkElement;
            if (frameworkElement != null && e.NewValue is ICommand)
            {
                frameworkElement.Loaded
                  += (o, args) =>
                  {
                      (e.NewValue as ICommand).Execute(null);
                  };
            }
        }

        public static ICommand GetLoadedCommand(DependencyObject depObj)
        {
            return (ICommand)depObj.GetValue(LoadedCommandProperty);
        }

        public static void SetLoadedCommand(
          DependencyObject depObj,
          ICommand value)
        {
            depObj.SetValue(LoadedCommandProperty, value);
        }

        #endregion LoadedCommand Behaviour

        #region UnLoadedCommand Behaviour

        /// <summary>
        /// UnLoadedCommand
        /// </summary>
        public static DependencyProperty UnLoadedCommandProperty
        = DependencyProperty.RegisterAttached(
             "UnLoadedCommand",
             typeof(ICommand),
             typeof(ElementLoadUnloadBehavior),
             new PropertyMetadata(null, OnUnLoadedCommandChanged));

        private static void OnUnLoadedCommandChanged
             (DependencyObject depObj, DependencyPropertyChangedEventArgs e)
        {
            var frameworkElement = depObj as FrameworkElement;
            if (frameworkElement != null && e.NewValue is ICommand)
            {
                frameworkElement.Unloaded
                  += (o, args) =>
                  {
                      (e.NewValue as ICommand).Execute(null);
                  };
            }
        }

        public static ICommand GetUnLoadedCommand(DependencyObject depObj)
        {
            return (ICommand)depObj.GetValue(UnLoadedCommandProperty);
        }

        public static void SetUnLoadedCommand(
          DependencyObject depObj,
          ICommand value)
        {
            depObj.SetValue(UnLoadedCommandProperty, value);
        }

        #endregion UnLoadedCommand Behaviour
    }
}