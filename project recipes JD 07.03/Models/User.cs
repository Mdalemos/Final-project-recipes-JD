namespace Models
{
    public class User
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string UserLogin { get; set; }
        public string Password { get; set; }

        public bool ISadm { get; set; }

        public User(string firstName, string lastName, string email, string userLogin, string password, bool iSadm)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            UserLogin = userLogin;
            Password = password;
            ISadm = iSadm;
        }

        public User()
        {
        }
    }
}
