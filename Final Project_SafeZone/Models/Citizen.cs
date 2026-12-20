using System;

namespace Final_Project_SafeZone
{
    public class Citizen : User
    {
        public Citizen(string username, string password, string fullName)
            : base(username, password, fullName) { }

        public override string RoleName()
        { return "Citizen"; }
    }
}
