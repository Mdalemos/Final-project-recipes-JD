using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository;
using Models;

namespace Services
{
    public class RecipesService
    {
        private string _connectionString; //*
        private RecipesRepository repository = new RecipesRepository();
        public RecipesService()
        {
            BaseConfigurations baseConfigurations = new BaseConfigurations();
            _connectionString = baseConfigurations.GetDatabaseConnectionString();
        }


        public class ResultadoOperacao
        {
            public bool Sucesso { get; set; }
            public string Mensagem { get; set; }
        }

        
        public ResultadoOperacao Insert(Recipes recipes)
        {
            
            Recipes existingRecipe = repository.GetByTitle(recipes.Title);

            if (existingRecipe != null)
            {

                return new ResultadoOperacao
                {
                    Sucesso = false,
                    Mensagem = "This recipe already exists."
                };
            }
            if (recipes.Title.Length > 30)
            {
                return new ResultadoOperacao
                {
                    Sucesso = false,
                    Mensagem = "The recipe title must be 30 characters or fewer."
                };
            }
            if (recipes.PreparationMethod.Length > 300)
            {
                return new ResultadoOperacao
                {
                    Sucesso = false,
                    Mensagem = "The preparation method must be 300 characters or fewer."
                };
            }
            if (recipes.PreparationTime < TimeSpan.FromMinutes(1) || recipes.PreparationTime > TimeSpan.FromMinutes(1440))
            {
                return new ResultadoOperacao
                {
                    Sucesso = false,
                    Mensagem = "the recipe preparation time limit is 24 hours"
                };
            }

            repository.Insert(recipes);

            return new ResultadoOperacao
            {
                Sucesso = true,
                Mensagem = "Recipe inserted."
            };

        }

        public Recipes GetRecipe(int recipeID)
        {
            return repository.GetRecipeById(recipeID);
        }



        public List<Recipes> GetTitleRecipes()
        {
            return repository.GetTitleRecipes();

        }
        public List<Recipes> GetAllRecipes()
        {
            RecipesRepository recipesRepository = new RecipesRepository();
            return recipesRepository.GetAllRecipes();
        }
        public void ToggleRecipeStatus(int recipeID)
        {
            RecipesRepository repository = new RecipesRepository();
            repository.ToggleRecipeStatus(recipeID);
        }
        public List<Recipes> GetAprovedRecipesByUser(int userId)
        {
            
            return repository.GetAprovedRecipesByUser(userId);
        }
        public List<Recipes> GetNotAprovedRecipesByUser(int userId)
        {
            
            return repository.GetNotAprovedRecipesByUser(userId);
        }
    }
}
