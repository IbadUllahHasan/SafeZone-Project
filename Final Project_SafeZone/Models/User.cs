using System;

namespace Final_Project_SafeZone
{
    public abstract class User
    {
        private string username;
        private string password;
        private string fullName;

        public string Username
        {
            get { return username; }
            set
            {
                if (value == null || value.Trim() == "")
                    throw new ArgumentException("Username cannot be empty.");
                username = value.Trim();
            }
        }

        public string Password
        {
            get { return password; }
            set
            {
                if (value == null || value.Length < 4)
                    throw new ArgumentException("Password must be at least 4 characters.");
                password = value;
            }
        }

        public string FullName
        {
            get { return fullName; }
            set
            {
                if (value == null || value.Trim() == "")
                    throw new ArgumentException("Full name cannot be empty.");
                fullName = value.Trim();
            }
        }

        // Values go through the properties above, so the checks also run at creation
        public User(string username, string password, string fullName)
        {
            Username = username;
            Password = password;
            FullName = fullName;
        }

        public abstract string RoleName();

        public override string ToString()
        {
            return FullName;
        }
    }
}
