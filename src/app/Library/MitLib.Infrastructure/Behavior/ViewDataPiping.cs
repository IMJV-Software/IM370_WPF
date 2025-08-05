// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ViewDataPiping.cs" company="MIT">
// Copyright 2017 All Rights Reserved
// </copyright>
// <summary>
// Expose WPF read-only DependencyProperty of UI elements.
// </summary>
// <author> MIT-SGP\mqli </author>
// <date> 07-11-2017 </date>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Behavior
{
    using System.Windows;

    /// <summary>
    /// Defines the <see cref="ViewDataPiping" />
    /// </summary>
    public class ViewDataPiping
    {
        /// <summary>
        /// Defines the DataPipesProperty
        /// </summary>
        public static readonly DependencyProperty DataPipesProperty =
            DependencyProperty.RegisterAttached("DataPipes",
            typeof(DataPipeCollection),
            typeof(ViewDataPiping),
            new UIPropertyMetadata(null));

        /// <summary>
        /// The SetDataPipes
        /// </summary>
        /// <param name="o">The <see cref="DependencyObject"/></param>
        /// <param name="value">The <see cref="DataPipeCollection"/></param>
        public static void SetDataPipes(DependencyObject o, DataPipeCollection value)
        {
            o.SetValue(DataPipesProperty, value);
        }

        /// <summary>
        /// The GetDataPipes
        /// </summary>
        /// <param name="o">The <see cref="DependencyObject"/></param>
        /// <returns>The <see cref="DataPipeCollection"/></returns>
        public static DataPipeCollection GetDataPipes(DependencyObject o)
        {
            return (DataPipeCollection)o.GetValue(DataPipesProperty);
        }
    }

    /// <summary>
    /// Defines the <see cref="DataPipeCollection" />
    /// </summary>
    public class DataPipeCollection : FreezableCollection<DataPipe>
    {
    }

    /// <summary>
    /// Defines the <see cref="DataPipe" />
    /// </summary>
    public class DataPipe : Freezable
    {
        /// <summary>
        /// Gets or sets the Source
        /// </summary>
        public object Source
        {
            get { return (object)GetValue(SourceProperty); }
            set { SetValue(SourceProperty, value); }
        }

        /// <summary>
        /// Defines the SourceProperty
        /// </summary>
        public static readonly DependencyProperty SourceProperty =
            DependencyProperty.Register("Source", typeof(object), typeof(DataPipe),
            new FrameworkPropertyMetadata(null, new PropertyChangedCallback(OnSourceChanged)));

        /// <summary>
        /// The OnSourceChanged
        /// </summary>
        /// <param name="d">The <see cref="DependencyObject"/></param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/></param>
        private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((DataPipe)d).OnSourceChanged(e);
        }

        /// <summary>
        /// The OnSourceChanged
        /// </summary>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/></param>
        protected virtual void OnSourceChanged(DependencyPropertyChangedEventArgs e)
        {
            Target = e.NewValue;
        }

        /// <summary>
        /// Gets or sets the Target
        /// </summary>
        public object Target
        {
            get { return (object)GetValue(TargetProperty); }
            set { SetValue(TargetProperty, value); }
        }

        /// <summary>
        /// Defines the TargetProperty
        /// </summary>
        public static readonly DependencyProperty TargetProperty =
            DependencyProperty.Register("Target", typeof(object), typeof(DataPipe),
            new FrameworkPropertyMetadata(null));

        /// <summary>
        /// The CreateInstanceCore
        /// </summary>
        /// <returns>The <see cref="Freezable"/></returns>
        protected override Freezable CreateInstanceCore()
        {
            return new DataPipe();
        }
    }
}