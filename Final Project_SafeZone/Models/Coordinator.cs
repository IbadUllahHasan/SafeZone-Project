using System;

namespace Final_Project_SafeZone
{
    public class Coordinator : User
    {
        public Coordinator(string username, string password, string fullName)
            : base(username, password, fullName) { }

        public override string RoleName() { return "Coordinator"; }
    }
}
