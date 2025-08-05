// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RecipeUpdatedEvent.cs" company="">
//
// </copyright>
// <summary>
//   The recipe updated event.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Events
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.RecipeDatas;
    using System;
    using System.Collections.Generic;
using System.Windows.Media;

    /// <summary>
    /// The recipe updated event.
    /// </summary>
    public class RecipeEvent : CompositePresentationEvent<RecipeInfo>//MQ TODELETE?
    {
    }

    /// <summary>
    /// The Recipe Load Request event.
    /// </summary>
    public class RecipeLoadRequestEvent : CompositePresentationEvent<object>
    {
    }

    /// <summary>
    /// The Recipe Add event
    /// </summary>
    public class RecipeAddEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Recipe Edit event
    /// </summary>
    public class RecipeEditEvent : CompositePresentationEvent<RecipeData>
    {
    }

    /// <summary>
    /// The Recipe Edit event
    /// </summary>
    public class RecipeDeleteEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Recipe Page update event.
    /// </summary>
    public class RecipePageUpdateEvent : CompositePresentationEvent<Tuple<string, RecipeStatus>>
    {
    }

    /// <summary>
    /// For selected PackageInfoDto data display in Recipe Module.
    /// REMARKS:Only publish in PachakgeMgmt Edit to update all PackagePage with selected PackageInfoDto.
    /// REMARKS:all views display packageInfoDto in Recipe Module need to subscribe this event to update PackageInfoDto
    /// </summary>
    public class RecipeSelectedPackageDisplayEvent : CompositePresentationEvent<PackageInfoDto>
    {
    }

    /// <summary>
    /// Update selected/running package parameter data between different modules.
    /// REMARKS:Only handle in Module level classes. i.e. subscribe in PackageMgmtViewModel, DatalogNavigationViewModel, SetupNavigationViewModel
    /// </summary>
    public class PackageParameterUpdateEvent : CompositePresentationEvent<PackageInfoDto>
    {
    }

    /// <summary>
    /// Update package collection with Add, Copy, Delete action.
    /// </summary>
    public class PackageCollectionUpdateEvent : CompositePresentationEvent<string> { }

    /// <summary>
    /// The Package Add update event.
    /// </summary>
    public class PackageAddEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Package Copy update event.
    /// </summary>
    public class PackageCopyEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// Setup Bin Code Color Update Event
    /// </summary>
    public class BinCodeColorUpdateEvent : CompositePresentationEvent<List<Tuple<short, System.Windows.Media.Color>>> { }

    /// <summary>
    /// Request Bin Code Color Update Event
    /// </summary>
    public class BinCodeColorUpdateRequestEvent : CompositePresentationEvent<List<Color>> { }

    /// <summary>
    /// RecipeDatabaseAddedEvent
    /// </summary>
    public class RecipeDatabaseAddedEvent : CompositePresentationEvent<object> { }

    /// <summary>
    /// RecipeDatabaseUpdatedEvent
    /// </summary>
    public class RecipeDatabaseUpdatedEvent : CompositePresentationEvent<object> { }

    /// <summary>
    /// RecipeDatabaseDeletedEvent
    /// </summary>
    public class RecipeDatabaseDeletedEvent : CompositePresentationEvent<string> { }

    /// <summary>
    /// To inform globally the loaded Recipe with RecipeName and PackageName information.
    /// string(1) = RecipeName, string(2) = PackageName
    /// </summary>
    public class RecipeLoadedEvent : CompositePresentationEvent<Tuple<string, string>> { }

    /// <summary>
    /// The Recipe Copy event
    /// </summary>
    public class RecipeCopyEvent : CompositePresentationEvent<bool>
    {
    }

    /// <summary>
    /// RecipeImportedGPZipFileEvent
    /// </summary>
    public class RecipeImportedGPZipFileEvent : CompositePresentationEvent<int>
    {
    }

    /// <summary>
    /// RecipeExportedGPZipFileEvent
    /// </summary>
    public class RecipeExportedGPZipFileEvent : CompositePresentationEvent<int>
    {
    }

    /// <summary>
    /// PPSelect Recipe Load Event Complete
    /// </summary>
    public class RecipePPSelectLoadDoneEvent : CompositePresentationEvent<int>
    {
    }

    public class UpdateStripInfoEvent : CompositePresentationEvent<int>
    {
    }

    public class AutoCreateStripMapEvent : CompositePresentationEvent<int>
    {
    }

    public class AutoLoadStripMapEvent : CompositePresentationEvent<int>
    {
    }

    public class RecipeLoadFailEvent : CompositePresentationEvent<string>
    {
    }
}