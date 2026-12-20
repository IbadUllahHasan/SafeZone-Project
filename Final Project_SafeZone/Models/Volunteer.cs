using System;

namespace Final_Project_SafeZone
{
    public class Volunteer : User
    {
        public Volunteer(string username, string password, string fullName)
            : base(username, password, fullName) { }

        public override string RoleName() { return "Volunteer"; }
    }
}
