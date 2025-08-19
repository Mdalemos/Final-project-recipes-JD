using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Services;
namespace Final_project_recipes_JD.Pages
{
    public class RecipesModel : PageModel
    {


        [BindProperty(SupportsGet = true)]
        public int RecipeID { get; set; }  //Ok

        public Recipes Recipe { get; set; }

        public int UserID { get; set; }
        public List<Recipeingredients> Recipeingredients { get; set; }

        [BindProperty]
        public string Description { get; set; }

        [BindProperty]

        public string DescriptionC { get; set; }

        [TempData]
        public string? MensagemSucesso { get; set; }
        [TempData]
        public string? MensagemErro { get; set; }

        public List<Comments> listcomments { get; set; } = new List<Comments>();

        [BindProperty]
        public bool IsFavorited { get; set; }

        [BindProperty]
        public double AverageRating { get; set; }  // Avaliação média da receita

        [BindProperty]
        public int Classification { get; set; }
        public IActionResult OnGet(int RecipeID)
        {
            this.RecipeID = RecipeID;

            if (RecipeID > 0)
            {
                //1.exibe as caracteristicas da receita
                RecipesService recipesService = new RecipesService();
                Recipe = recipesService.GetRecipe(RecipeID);

                //2.exibe o ingrediente e  seus aspetos
                IngredientService ingredientService = new IngredientService();
                Recipeingredients = ingredientService.GetIngredients(RecipeID);

                //3.exibe os comentários:

                CommentsService commentsService = new CommentsService();
                listcomments = commentsService.GetAllComments(RecipeID);

                //4.classificação média

                RatingService ratingService = new RatingService();
                this.AverageRating = ratingService.GetAverageRatingByRecipe(RecipeID);

                //5.favoritos
                 int? UserID = HttpContext.Session.GetInt32("UserID");
                if (UserID != null)
                {
                    FavoriteService favService = new FavoriteService();
                    IsFavorited = favService.IsFavorite(UserID.Value, Recipe.RecipeID);
                }


            }
            return Page();
        }
        public IActionResult OnPostAddComment()
        {

            int? UserID = HttpContext.Session.GetInt32("UserID");

            if (UserID == null)
            {
                return RedirectToPage("/Login");

            }


            CommentsService CS = new CommentsService();

            try
            {
                bool success = CS.Insert(this.DescriptionC, this.RecipeID, UserID.Value);
                if (success)
                {
                    MensagemSucesso = "Comment published.";
                    return RedirectToPage((new { RecipeID = this.RecipeID }));
                }
                else
                {
                    MensagemErro = "Invalid comment: greater than 100 characters";
                    return RedirectToPage((new { RecipeID = this.RecipeID }));// Retorna para mesma página com erro
                }
            }
            catch
            {
                MensagemErro = "Error trying to post comment. Please try again.";
                return RedirectToPage((new { RecipeID = this.RecipeID }));
            }





        }
        public IActionResult OnPostAddFavorite(int RecipeID)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToPage("/Login");

            FavoriteService favService = new FavoriteService();


            if (favService.AddFavorite(userId.Value, RecipeID))
            {
                return RedirectToPage(new { RecipeID = this.RecipeID });
            }

            return Page();
        }

        public IActionResult OnPostRemoveFavorite(int RecipeID)
        {
            int? UserID = HttpContext.Session.GetInt32("UserID");
            if (UserID == null) return RedirectToPage("/Login");

            FavoriteService favService = new FavoriteService();

            favService.RemoveFavorite(UserID.Value, RecipeID);
            return RedirectToPage((new { RecipeID = this.RecipeID }));


        }
        public IActionResult OnPostAddRating(int RecipeID)
        {
            int? UserId = HttpContext.Session.GetInt32("UserID");
            if (UserId == null) return RedirectToPage("/Login");

            RatingService ratingService = new RatingService();

            try
            {
                bool sucess = ratingService.AddRating(UserId.Value, RecipeID, this.Classification);
                if (sucess)
                {
                    MensagemSucesso = "Rating published.";
                    return RedirectToPage((new { RecipeID = this.RecipeID }));
                }
                else
                {
                    MensagemErro = "Invalid rating";
                    return RedirectToPage((new { RecipeID = this.RecipeID }));
                }
            }
            catch
            {
                MensagemErro = "Error trying to post review. Please try again.";
                return RedirectToPage((new { RecipeID = this.RecipeID }));
            }
        }


    }

}
