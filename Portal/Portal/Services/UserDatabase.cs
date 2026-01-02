using Portal.Models;

namespace Portal.Services
{
    public class UserDatabase
    {
        private Dictionary<string, UserModel> users = new();

        public UserDatabase()
        {
            //Adds Testing Users
            var u1 = new UserModel
            {
                Username = "glados",
                Password = "cake",
            };

            var u2 = new UserModel
            {
                Username = "tacosoup",
                Password = "goated",
            };

            users.Add(u1.Username, u1);
            users.Add(u2.Username, u2);
        }

        //Makes sure username exists
        public bool checkUsername(string username)
        {
            return users.ContainsKey(username);
        }

        //Makes sure password matches whats stored
        public bool checkPassword(string username, string password) 
        {
            return users[username].Password == password;
        }
    }
}
