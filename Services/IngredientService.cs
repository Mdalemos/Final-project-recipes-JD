using Models;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class IngredientService
    {

        public class ResutadoOperacao
        {
            public bool Sucesso { get; set; }

            public string Mensagem { get; set; }
        }

        public ResutadoOperacao ValidateIngredient(string Title)
        {
            IngredientRepository IR1 = new IngredientRepository();

            TitleIngredients existingIngredient = IR1.GetByTitle(Title);

            if (existingIngredient != null)
            {
                return new ResutadoOperacao
                {
                    Sucesso = false,
                    Mensagem = "This ingredient already exists."
                };
            }
            IR1.Insert(Title);

            return new ResutadoOperacao
            {
                Sucesso = true,
                Mensagem = "Ingredient inserted."
            };



            //public void ValidateIngredient(string Title)
            //{
            //    IngredientRepository IR1 = new IngredientRepository();

            //    // if (string.IsNullOrWhiteSpace(Title))
            //    //{
            //    //     return false;
            //    // }
            //    // IR1.Insert(Title);
            //    // return true;


        }
        public List<Recipeingredients> GetIngredients(int recipeId)
        {
            IngredientRepository IR1 = new IngredientRepository();
            return IR1.GetIngredients(recipeId);

        }
       
    }
}


