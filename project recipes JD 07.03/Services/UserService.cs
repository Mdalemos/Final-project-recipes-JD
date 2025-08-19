
using Models;
using Repository;

namespace Services
{
    public class UserService
    {

        public bool CheckUserLoginPassword(string UserLogin, string Password)
        {

            UserRepository repository = new UserRepository();

            return (repository.GET(UserLogin, Password));
            ;
        }

        public bool ValidateField(User user1)
        {
            // Validação do primeiro nome
            if (string.IsNullOrEmpty(user1.FirstName))
            {
                Console.WriteLine("The first name cannot be empty.");
                return false;
            }
            if (user1.FirstName.Length > 10)
            {
                Console.WriteLine("The maximum number of characters for the first name is 10.");
                return false;
            }

            // Validação do sobrenome
            if (string.IsNullOrEmpty(user1.LastName))
            {
                Console.WriteLine("The last name cannot be empty.");
                return false;
            }
            if (user1.LastName.Length > 10)
            {
                Console.WriteLine("The maximum number of characters for the last name is 10.");
                return false;
            }

            // Validação do email
            if (string.IsNullOrEmpty(user1.Email))
            {
                Console.WriteLine("The email cannot be empty.");
                return false;
            }
            if (user1.Email.Length > 20)
            {
                Console.WriteLine("The maximum number of characters for the email is 20.");
                return false;
            }

            // Validação do login do usuário
            if (string.IsNullOrEmpty(user1.UserLogin))
            {
                Console.WriteLine("The username cannot be empty.");
                return false;
            }
            if (user1.UserLogin.Length > 10)
            {
                Console.WriteLine("The maximum number of characters for the username is 10.");
                return false;
            }

            // Validação da senha
            if (string.IsNullOrEmpty(user1.Password))
            {
                Console.WriteLine("The password cannot be empty.");
                return false;
            }

            // Caso todas as validações sejam bem-sucedidas, insere o usuário no repositório
            UserRepository repository = new UserRepository();
            repository.Insert(user1);

            return true; // Retorna verdadeiro se tudo for válido
        }

    }
}
