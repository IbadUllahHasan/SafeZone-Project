using System;

namespace Final_Project_SafeZone
{
    // One shared "storage box" for the whole app.
    // static = belongs to the class itself, so every form can use Data.Requests directly.
    public static class Data
    {
        public static User[] Users = new User[20];
        public static int UserCount = 0;

        public static HelpRequest[] Requests = new HelpRequest[100];
        public static int RequestCount = 0;

        public static User CurrentUser;   // who is logged in right now

        public static void Init()
        {
            AddUser(new Citizen("ibad", "1234", "Ibad"));
            AddUser(new Citizen("mehmet", "1234", "Mehmet Yilmaz"));
            AddUser(new Volunteer("ali", "1234", "Ali Kaya"));
            AddUser(new Volunteer("ibad", "1234", "Ibad"));
            AddUser(new Coordinator("admin", "admin", "Coordinator"));

            // A few sample requests so the queue is not empty during demos
            AddRequest(new MedicalRequest((Citizen)Users[0], "Bornova", 3, true));
            AddRequest(new FoodRequest((Citizen)Users[1], "Karsiyaka", 10, false));
        }

        public static void AddUser(User u)
        {
            Users[UserCount] = u;
            UserCount++;
        }

        public static User FindUser(string username, string password)
        {
            for (int i = 0; i < UserCount; i++)
            {
                if (Users[i].Username == username && Users[i].Password == password)
                    return Users[i];
            }
            return null;   // not found
        }

        public static void AddRequest(HelpRequest r)
        {
            if (RequestCount >= Requests.Length)
                throw new Exception("Request list is full.");

            r.Id = RequestCount + 1;
            Requests[RequestCount] = r;
            RequestCount++;
        }

        // Bubble sort: highest priority first
        public static void SortRequests()
        {
            for (int i = 0; i < RequestCount - 1; i++)
            {
                for (int j = 0; j < RequestCount - 1 - i; j++)
                {
                    if (Requests[j].CalculatePriority() < Requests[j + 1].CalculatePriority())
                    {
                        HelpRequest temp = Requests[j];
                        Requests[j] = Requests[j + 1];
                        Requests[j + 1] = temp;
                    }
                }
            }
        }
    }
}
