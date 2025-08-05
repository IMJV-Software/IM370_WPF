using Microsoft.Practices.Prism.Events;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.Events;
using MitLib.Infrastructure.Interfaces;
using MitLib.Infrastructure.Services;
using MitLib.Utility;
using MitLib.Utility.Mapper;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Reflection;
using MitLib.Infrastructure.RecipeDatas;

namespace MitLib.Infrastructure.RecipeHandlers
{
    //[Export(typeof(IRecipeHandler))]
    public class RecipeHandler<TRecipeDto, TRecipeData> : IRecipeHandler
        where TRecipeDto : class, new()
        where TRecipeData : class, new()
    {
        [Import(typeof(IConnectionStringProvider), AllowRecomposition = true)]
        private IConnectionStringProvider _connectionStringProvider;

        [Import(typeof(IEventAggregator), AllowRecomposition = true)]
        private IEventAggregator _eventAggregator;

        private RecipeManagementService<TRecipeDto> RecipeService;
        //[Import("RecipeManagementService", typeof(IMachineDataService<>))]
        //private IMachineDataService<TRecipeDto> RecipeService;

        private TRecipeData RecipeData;

        public void Initialize()
        {
            RecipeService = new RecipeManagementService<TRecipeDto>(_connectionStringProvider);
            //RecipeData = new TRecipeData();
            //RecipeService.Initialize(_connectionStringProvider);
        }

        public bool LoadRecipe(string recipeName)
        {
            TRecipeDto recipeDto = new TRecipeDto();
            var recipelist = RecipeService.FindAll();

            recipeDto = recipelist.FirstOrDefault(x => (string)x.GetType().GetProperty("RecipeName").GetValue(x, null) == recipeName);

            if (recipeDto == null)
                return false;
            if (RecipeData == null)
                RecipeData = new TRecipeData();

            DataMapper<TRecipeDto, TRecipeData>.MapValues(recipeDto, RecipeData);
            _eventAggregator.GetEvent<PackageLoadFromRecipeRequestEvent>().Publish(GetRecipeDataProperty<string>("PackageName"));
           // _eventAggregator.GetEvent<RecipeLoadedEvent>().Publish(new Tuple<string, string>(GetRecipeDataProperty<string>("RecipeName"), GetRecipeDataProperty<string>("PackageName")));
            return true;
        }

        public bool AddRecipe(object RecipeObj)
        {
            var recipeData = RecipeObj as TRecipeData;
            var recipeDto = new TRecipeDto();
            DataMapper<TRecipeData, TRecipeDto>.MapValues(recipeData, recipeDto);

            int result = RecipeService.AddItem(recipeDto);
            if (result != 1)
                return false;

            _eventAggregator.GetEvent<RecipeDatabaseAddedEvent>().Publish(recipeData);
            return true;
        }

        public bool UpdateRecipe(object RecipeObj)
        {
            var recipeData = RecipeObj as TRecipeData;
            var recipeName = MethodPool.GetPropertyValue<string>("RecipeName", recipeData);
            var recipeDto = new TRecipeDto();
            DataMapper<TRecipeData, TRecipeDto>.MapValues(recipeData, recipeDto);

            int result = RecipeService.Update(recipeDto);

            if (result != 1)
                return false;

            _eventAggregator.GetEvent<RecipeDatabaseUpdatedEvent>().Publish(recipeData);

            if (GetRecipeDataProperty<string>("RecipeName") == recipeName) //Reload Recipe
            {
                LoadRecipe(recipeName);
            }

            return true;
        }

        public bool RemoveRecipe(string recipeName)
        {
            TRecipeDto recipeDto = new TRecipeDto();
            var recipelist = RecipeService.FindAll();

            recipeDto = recipelist.FirstOrDefault(x => (string)x.GetType().GetProperty("RecipeName").GetValue(x, null) == recipeName);

            if (recipeDto != null)
            {
                var recipeNameProp = recipeDto.GetType().GetProperty("RecipeName");
                int result = RecipeService.Delete(((ColumnAttribute)Attribute.GetCustomAttribute(recipeNameProp, typeof(ColumnAttribute))).Name,
                    recipeNameProp.GetValue(recipeDto, null).ToString());

                if (result != 1)
                    return false;
            }

            // yik : don't publish here as this routine maybe used by RMS to create RMS recipe
            //_eventAggregator.GetEvent<RecipeDatabaseDeletedEvent>().Publish(recipeName);

            return true;
        }

        public object GetRecipe(string columnName, string value)
        {
            var recipelist = RecipeService.FindAll();

            TRecipeDto recipeDto = null;
            foreach (var recipe in recipelist)
            {
                var props = recipe.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
                foreach (var prop in props)
                {
                    var columnAtt = (ColumnAttribute)Attribute.GetCustomAttribute(prop, typeof(ColumnAttribute));
                    if (columnAtt == null)
                        continue;
                    string recipeName = null;
                    if (columnAtt.Name == columnName)
                        recipeName = prop.GetValue(recipe, null).ToString();

                    if (recipeName == value)
                        recipeDto = recipe;
                }

                if (recipeDto != null)
                    break;
            }
            //TRecipeDto recipeDto = recipelist.FirstOrDefault(x => x.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
            //.First(y => columnAtt.Name == columnName)
            //.GetValue(x, null).ToString() == value);

            if (recipeDto == null)
                return null;

            TRecipeData recipeData = new TRecipeData();
            DataMapper<TRecipeDto, TRecipeData>.MapValues(recipeDto, recipeData);
            return recipeData;
        }

        public T GetRecipeDataProperty<T>(string propName)
        {
            return MethodPool.GetPropertyValue<T>(propName, RecipeData);
        }

        public object GetRecipeData()
        {
            Type type = this.GetType();
            var prop = this.GetType().GetField("RecipeData", BindingFlags.Instance | BindingFlags.NonPublic);
            return prop.GetValue(this);
        }

        public IList<T> GetRecipesData<T>(string columnName)
        {
            var columnDatas = RecipeService.GetColumn<T>(columnName);
            return columnDatas;
        }

        public IEnumerable<object> GetAllRecipe()
        {
            IList<object> returnlist = new List<object>();
            var recipelist = RecipeService.FindAll();
            foreach (var recipedto in recipelist)
            {
                TRecipeData recipeData = new TRecipeData();
                DataMapper<TRecipeDto, TRecipeData>.MapValues(recipedto, recipeData);
                returnlist.Add(recipeData);
            }

            return returnlist;
        }

        /// <summary>
        /// Generate default recipedata
        /// </summary>
        /// <returns></returns>
        public object GetDefaultRecipeData()
        {
            RecipeData defaultrecipe = new RecipeData();

            foreach (PropertyInfo property in defaultrecipe.GetType().GetProperties())
            {
                object value = property.GetValue(defaultrecipe, null);
                if (value==null)
                {
                    property.SetValue(defaultrecipe, "0", null);
                }
            }
            return (object)defaultrecipe;
        }
    }

    public class RecipeHandlerBase : IRecipeHandler //Sample Basic Class To Be Created //To make MEF Catalog detect Handler(Not working for open generic type)
    {
        public void Initialize()
        {
            throw new NotImplementedException();
        }

        public bool AddRecipe(object RecipeObj)
        {
            throw new NotImplementedException();
        }

        public bool LoadRecipe(string name)
        {
            throw new NotImplementedException();
        }

        public bool UpdateRecipe(object RecipeObj)
        {
            throw new NotImplementedException();
        }

        public bool RemoveRecipe(string name)
        {
            throw new NotImplementedException();
        }

        public T GetRecipeDataProperty<T>(string propName)
        {
            throw new NotImplementedException();
        }

        public object GetRecipeData()
        {
            throw new NotImplementedException();
        }

        public object GetRecipe(string columnName, string value)
        {
            throw new NotImplementedException();
        }

        public IList<T> GetRecipesData<T>(string columnName)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<object> GetAllRecipe()
        {
            throw new NotImplementedException();
        }

        public object GetDefaultRecipeData()
        {
            throw new NotImplementedException();
        }
    }
}