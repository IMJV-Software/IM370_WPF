using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.RecipeDatas;
using MitLib.Infrastructure.RecipeHandlers;

namespace MitLib.Infrastructure.Factory
{
    public class RecipeHandlerFactory
    {
        public IRecipeHandler CreateC330iRecipeHandler()
        {
            return new RecipeHandler<RecipeManagementDto, RecipeData>();
        }

        public IRecipeHandler CreateBaseRecipeHandler() //Sample
        {
            return new RecipeHandlerBase();
        }
    }
}