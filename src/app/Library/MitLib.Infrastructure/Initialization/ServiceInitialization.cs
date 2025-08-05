using MitLib.Infrastructure.Factory;
using System;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;

namespace MitLib.Infrastructure.Initialization
{
    public static class ServiceInitialization
    {
        public static CompositionBatch Initialize(string machineModel)
        {
            switch (machineModel)
            {
                case "330i":
                    {
                        CompositionBatch batch = new CompositionBatch();
                        RecipeHandlerFactory recipeHandlerFactory = new RecipeHandlerFactory();
                        var recipeHandler = recipeHandlerFactory.CreateC330iRecipeHandler();
                        var recipeHandlerPart = AttributedModelServices.CreatePart(recipeHandler);
                        batch.AddPart(recipeHandlerPart);

                        PackageHandlerFactory packageHandlerFactory = new PackageHandlerFactory();
                        var packageHandler = packageHandlerFactory.CreateC330iPackageHandler();
                        var packageHandlerPart = AttributedModelServices.CreatePart(packageHandler);
                        batch.AddPart(packageHandlerPart);

                        RaCPackageHandlerFactory racpackageHandlerFactory = new RaCPackageHandlerFactory();
                        var racpackageHandler = racpackageHandlerFactory.CreateC330iRaCPackageHandler();
                        var racpackageHandlerPart = AttributedModelServices.CreatePart(racpackageHandler);
                        batch.AddPart(racpackageHandlerPart);

                        SharedMemServiceFactory sharedMemServiceFactory = new SharedMemServiceFactory();
                        var sharedMemService = sharedMemServiceFactory.CreateC330iSharedMemService();
                        var sharedMemServicePart = AttributedModelServices.CreatePart(sharedMemService);
                        batch.AddPart(sharedMemServicePart);

                        return batch;
                    }
                case "Sample":
                    {
                        CompositionBatch batch = new CompositionBatch();
                        RecipeHandlerFactory recipeHandlerFactory = new RecipeHandlerFactory();
                        var recipeHandler = recipeHandlerFactory.CreateBaseRecipeHandler();
                        var recipeHandlerPart = AttributedModelServices.CreatePart(recipeHandler);
                        batch.AddPart(recipeHandlerPart);

                        PackageHandlerFactory packageHandlerFactory = new PackageHandlerFactory();
                        var packageHandler = packageHandlerFactory.CreateBasePackageHandler();
                        var packageHandlerPart = AttributedModelServices.CreatePart(packageHandler);
                        batch.AddPart(packageHandlerPart);

                        RaCPackageHandlerFactory racpackageHandlerFactory = new RaCPackageHandlerFactory();
                        var racpackageHandler = racpackageHandlerFactory.CreateBaseRaCPackageHandler();
                        var racpackageHandlerPart = AttributedModelServices.CreatePart(racpackageHandler);
                        batch.AddPart(racpackageHandlerPart);

                        SharedMemServiceFactory sharedMemServiceFactory = new SharedMemServiceFactory();
                        var sharedMemService = sharedMemServiceFactory.CreateBaseSharedMemService();
                        var sharedMemServicePart = AttributedModelServices.CreatePart(sharedMemService);
                        batch.AddPart(sharedMemServicePart);
                        return batch;
                    }
            }

            throw new ApplicationException("Service Initialization Failed!");
        }
    }
}