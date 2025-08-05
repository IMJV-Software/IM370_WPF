// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MitAppBootstrapper.cs" company="">
//
// </copyright>
// <summary>
//   The mit app bootstrapper.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitApp.Desktop
{
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Logging;
    using Microsoft.Practices.Prism.MefExtensions;
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.RecipeHandlers;
    using MitLib.Infrastructure.Views;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.Windows;
    using System.Windows.Threading;

    /// <summary>
    /// The mit app bootstrapper.
    /// </summary>
    public class MitAppBootstrapper : MefBootstrapper
    {
        private ProgressBarView progressBar;

        private bool autoHandleException = false;
        //
        [ImportMany(AllowRecomposition = true)]
        public IEnumerable<IRecipeHandler> Settings { get; set; }

        /// <summary>
        /// The log unhandled exception.
        /// </summary>
        /// <param name="sender">
        /// The sender.
        /// </param>
        /// <param name="e">
        /// The e.
        /// </param>
        public void LogUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            //this.Log().Error("An unhandled exception has occurred", e.Exception);
            Logger.Log(e.Exception.ToString(), Category.Exception, Priority.High);

            if (autoHandleException)
            {
                // avoid prompting exception
                e.Handled = true;
            }
        }

        public void LogUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            //this.Log().Error("An unhandled exception has occurred", e.Exception);
            Logger.Log((e.ExceptionObject as Exception).ToString(), Category.Exception, Priority.High);
        }

        public override void Run(bool runWithDefaultConfiguration)
        {
            base.Run(runWithDefaultConfiguration);
        }

        protected override void InitializeModules()
        {
            base.InitializeModules();
            App.Current.MainWindow.Show();
            progressBar.Close();
            var eventAggregator = Container.GetExportedValue<IEventAggregator>();
            eventAggregator.GetEvent<MitLib.Infrastructure.Events.InitializationDoneEvent>().Publish(true);
        }

        /// <summary>
        /// The initialize shell.
        /// </summary>
        protected override void InitializeShell()
        {
            base.InitializeShell();
            App.Current.MainWindow = (Window)this.Shell;

            App.Current.DispatcherUnhandledException +=
                new DispatcherUnhandledExceptionEventHandler(this.LogUnhandledException);
            AppDomain.CurrentDomain.UnhandledException += LogUnhandledException;
        }

        /// <summary>
        /// The create shell.
        /// </summary>
        /// <returns>
        /// The <see cref="DependencyObject"/>.
        /// </returns>
        protected override DependencyObject CreateShell()
        {
            return this.Container.GetExportedValue<Shell>();
        }

        /// <summary>
        /// 1. The create module catalog.
        /// </summary>
        /// <returns>
        /// The <see cref="IModuleCatalog"/>.
        /// </returns>
        protected override IModuleCatalog CreateModuleCatalog()
        {
            return new DirectoryModuleCatalog() { ModulePath = AppDomain.CurrentDomain.BaseDirectory };
            //return new PrioritizedDirectoryModuleCatalog() { ModulePath = AppDomain.CurrentDomain.BaseDirectory };
        }

        protected override void ConfigureModuleCatalog()
        {
            base.ConfigureModuleCatalog();
        }

        /// <summary>
        /// 2. Configures the <see cref="AggregateCatalog"/> used by MEF.
        /// </summary>
        protected override void ConfigureAggregateCatalog()
        {
            base.ConfigureAggregateCatalog();
            //this.AggregateCatalog.Catalogs.Add(new AssemblyCatalog(typeof(Shell).Assembly));
            //this.AggregateCatalog.Catalogs.Add(new AssemblyCatalog(typeof(AutoPopulateExportedViewsBehavior).Assembly));
            this.AggregateCatalog.Catalogs.Add(new AssemblyCatalog(typeof(MitAppBootstrapper).Assembly));
            DirectoryCatalog catalog = new DirectoryCatalog(".");
            this.AggregateCatalog.Catalogs.Add(catalog);

            var catalogname = catalog.LoadedFiles;
            ModuleNames.GetOrRemoveName(catalogname);
        }

        protected override void ConfigureContainer()
        {
            base.ConfigureContainer();
            //var batch = new CompositionBatch();
            //RecipeHandlerFactory recipehandlerfactory = new RecipeHandlerFactory();
            //IRecipeHandler recipeHandler = recipehandlerfactory.CreateC330iRecipeHandler();
            //var part1 = System.ComponentModel.Composition.AttributedModelServices.CreatePart(recipeHandler);
            //batch.AddPart(part1);

            var batch = ServiceInitialization.Initialize("330i");
            Container.Compose(batch);
            var a = Container.GetExportedValue<IRecipeHandler>();
            //var b = Container.GetExportedValue<RecipeManagementService<RecipeManagementDto>>("RecipeManagementService");
        }

        /// <summary>
        /// 3. The configure default region behaviors.
        /// </summary>
        /// <returns>
        /// The <see cref="IRegionBehaviorFactory"/>.
        /// </returns>
        protected override IRegionBehaviorFactory ConfigureDefaultRegionBehaviors()
        {
            var factory = base.ConfigureDefaultRegionBehaviors();
            //factory.AddIfMissing("AutoPopulateExportedViewsBehavior", typeof(AutoPopulateExportedViewsBehavior));
            return factory;
        }

        protected override RegionAdapterMappings ConfigureRegionAdapterMappings()
        {
            RegionAdapterMappings mappings = base.ConfigureRegionAdapterMappings();
            return mappings;
        }

        /// <summary>
        /// The create logger.
        /// </summary>
        /// <returns>
        /// The <see cref="ILoggerFacade"/>.
        /// </returns>
        protected override ILoggerFacade CreateLogger()
        {
            progressBar = new ProgressBarView("Initializing IMJV Applications...");
            progressBar.Show();
            return new Log4NetLogger();
        }
    }
}