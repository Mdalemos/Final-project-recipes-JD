using Models;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Services.IngredientService;

namespace Services
{
    public class DifficultylevelsService
    {
        public string _connectionString;
        DifficultylevelsRepository _repository = new DifficultylevelsRepository();

        public DifficultylevelsService()
        {
            BaseConfigurations baseConfigurations = new BaseConfigurations();
            _connectionString = baseConfigurations.GetDatabaseConnectionString();
        }



        public List<Difficultylevels> DifficultylevelsList()
        {
            List<Difficultylevels> difficultylevels = _repository.GetDifficultylevelsList();
            return difficultylevels;

        }

        public ResutadoOperacao ValidateDifficultylevels(string Levels)
        {
            DifficultylevelsRepository CR1 = new DifficultylevelsRepository();

            Difficultylevels existingLevels = CR1.GetByLevels(Levels);

            if (existingLevels != null)
            {
                return new ResutadoOperacao
                {
                    Sucesso = false,
                    Mensagem = "This Difficulty levels already exists."
                };
            }
            CR1.Insert(Levels);

            return new ResutadoOperacao
            {
                Sucesso = true,
                Mensagem = "Difficulty levels inserted."
            };
        }
    }
}
