using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using static Services.IngredientService;

namespace Services
{
    public class CategorysService
    {

        public string _connectionString;
        CategorysRepository _repository = new CategorysRepository();

        public CategorysService()
        {
            BaseConfigurations baseConfigurations = new BaseConfigurations();
            _connectionString = baseConfigurations.GetDatabaseConnectionString();
        }



        public List<Categorys> CategoryList()
        {
            List<Categorys> category = _repository.GetCategoryList();
            return category;

        }


        public ResutadoOperacao ValidateCategory(string Description)
        {
            CategorysRepository CR1 = new CategorysRepository();

            Categorys existingCategory = CR1.GetByCategory(Description);

            if (existingCategory != null)
            {
                return new ResutadoOperacao
                {
                    Sucesso = false,
                    Mensagem = "This category already exists."
                };
            }
            CR1.Insert(Description);

            return new ResutadoOperacao
            {
                Sucesso = true,
                Mensagem = "Category inserted."
            };
        }
    }
}   



