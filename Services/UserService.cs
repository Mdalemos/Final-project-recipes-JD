
using Models;
using Repository;
using System.Runtime.Intrinsics.X86;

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

        public bool ValidateField(User user1, out string errorMessage)
        {
            UserRepository repository = new UserRepository();

            //validação userlogin igual
            if (repository.UserLoginExists(user1.UserLogin))
            {
                errorMessage =("This username is already in use.");
                return false;
            }
            //validação email igual
            if (repository.EmailExists(user1.Email))
            {
                errorMessage = ("This email is already in use.");
                return false;
            }
            // Validação do primeiro nome
            if (string.IsNullOrEmpty(user1.FirstName))
            {
                errorMessage = ("The first name cannot be empty.");
                return false;
            }
            if (user1.FirstName.Length > 10)
            {
                errorMessage = ("The maximum number of characters for the first name is 10.");
                return false;
            }

            // Validação do sobrenome
            if (string.IsNullOrEmpty(user1.LastName))
            {
                errorMessage = ("The last name cannot be empty.");
                return false;
            }
            if (user1.LastName.Length > 10)
            {
                errorMessage = ("The maximum number of characters for the last name is 10.");
                return false;
            }

            // Validação do email
            if (string.IsNullOrEmpty(user1.Email))
            {
                errorMessage = ("The email cannot be empty.");
                return false;
            }
            if (user1.Email.Length > 30)
            {
                errorMessage = ("The maximum number of characters for the email is 20.");
                return false;
            }

            // Validação do login do usuário
            if (string.IsNullOrEmpty(user1.UserLogin))
            {
                errorMessage = ("The username cannot be empty.");
                return false;
            }
            if (user1.UserLogin.Length > 10)
            {
                errorMessage = ("The maximum number of characters for the username is 10.");
                return false;
            }

            // Validação da senha
            if (string.IsNullOrEmpty(user1.Password))
            {
                errorMessage = ("The password cannot be empty.");
                return false;
            }

           
            
            repository.Insert(user1);
            errorMessage = null;
            return true; 
        }

        public int UserId(string username, string password)
        {

            UserRepository repository = new UserRepository();
            int result = repository.GetUserId(username, password);
            return result;


        }

        public List<User> GetAllUsers()
        {
            UserRepository repository = new UserRepository();
            return repository.GetAllUsers();
        }

        public void  ToggleAccountStatus(int userID)
        {
            UserRepository userRepository = new UserRepository();
            userRepository.ToggleUserStatus(userID);
            


        }

        public bool UpdatePersonalArea(User user)
        {
            //VERIFICAÇÃO DAS INFORMAÇÕES PESSOAIS, PARA REALIZAR, É PRECISO UTILIZAR OS MODELOS E BOOL AO INVES DE VOID.
            //if (string.IsNullOrEmpty(userID.FirstName))
            //{
            //    Console.WriteLine("The first name cannot be empty.");
            //    return false;
            //}
            //if (user1.FirstName.Length > 10)
            //{
            //    Console.WriteLine("The maximum number of characters for the first name is 10.");
            //    return false;
            //}

            //// Validação do sobrenome
            //if (string.IsNullOrEmpty(user1.LastName))
            //{
            //    Console.WriteLine("The last name cannot be empty.");
            //    return false;
            //}
            //if (user1.LastName.Length > 10)
            //{
            //    Console.WriteLine("The maximum number of characters for the last name is 10.");
            //    return false;
            //}

            //// Validação do email
            //if (string.IsNullOrEmpty(user1.Email))
            //{
            //    Console.WriteLine("The email cannot be empty.");
            //    return false;
            //}
            //if (user1.Email.Length > 20)
            //{
            //    Console.WriteLine("The maximum number of characters for the email is 20.");
            //    return false;
            //}

            //// Validação do login do usuário
            //if (string.IsNullOrEmpty(user1.UserLogin))
            //{
            //    Console.WriteLine("The username cannot be empty.");
            //    return false;
            //}
            //if (user1.UserLogin.Length > 10)
            //{
            //    Console.WriteLine("The maximum number of characters for the username is 10.");
            //    return false;
            //}

            //// Validação da senha
            //if (string.IsNullOrEmpty(user1.Password))
            //{
            //    Console.WriteLine("The password cannot be empty.");
            //    return false;
            //}

            UserRepository repository = new UserRepository();
            return repository.UpdatePersonalArea(user);
        }
        public User GetUserById(int userID)
        {
            UserRepository userRepository = new UserRepository();
            return userRepository.GetUserById(userID);



        }
        
        public bool IsUserAdm(int userID)
        {
            UserRepository userRepository= new UserRepository();
            return userRepository.IsUserAdm(userID);
        }
    }

}
