namespace Models
{
    public class User
    {
        public int UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string UserLogin { get; set; }
        public string Password { get; set; }

        public bool ISadm { get; set; }

        public bool activeaccount { get; set; }

        public User(int userID, string firstName, string lastName, string email, string userLogin, string password, bool iSadm, bool activeaccount)
        {
            UserID = userID;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            UserLogin = userLogin;
            Password = password;
            ISadm = iSadm;
            this.activeaccount = activeaccount;
        }

        public User()
        {
        }

        public User(int userID, string firstName, string lastName, string email, string userLogin, string password)
        {
            UserID = userID;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            UserLogin = userLogin;
            Password = password;
        }
    }
}
