using System;

namespace Final_Project_SafeZone
{
    public abstract class HelpRequest
    {
        private string location;
        private int peopleCount;
        private string status;

        public int Id { get; set; }
        public bool ChildrenInvolved { get; set; }
        public Volunteer AssignedTo { get; set; }

        // private set = can only be assigned inside this class (in the constructor)
        public Citizen Owner { get; private set; }

        public string Location
        {
            get { return location; }
            set
            {
                if (value == null || value.Trim() == "")
                    throw new ArgumentException("Location cannot be empty.");
                location = value.Trim();
            }
        }

        public int PeopleCount
        {
            get { return peopleCount; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException("PeopleCount", "People count must be at least 1.");
                peopleCount = value;
            }
        }

        // Only four legal values; anything else is refused
        public string Status
        {
            get { return status; }
            set
            {
                if (value != "Open" && value != "Assigned" && value != "Resolved" && value != "Completed")
                    throw new ArgumentException("Status must be Open, Completed, Assigned or Resolved.");
                status = value;
            }
        }

        // Full constructor
        public HelpRequest(Citizen owner, string location, int people, bool children)
        {
            if (owner == null)
                throw new ArgumentException("A request needs an owner.");

            Owner = owner;
            Location = location;
            PeopleCount = people;
            ChildrenInvolved = children;
            Status = "Open";
        }

        // Overloaded constructor: same name, fewer parameters.
        // this(...) calls the full constructor above with children = false.
        public HelpRequest(Citizen owner, string location, int people)
            : this(owner, location, people, false) { }

        public abstract int CalculatePriority();
        public abstract string TypeName();

        public string Details()
        {
            string text = TypeName() + " request #" + Id + "\n";
            text += "Location: " + Location + "   People: " + PeopleCount;
            if (ChildrenInvolved) text += "   (children involved)";
            text += "\nStatus: " + Status;
            return text;
        }

        public override string ToString()
        {
            return "[" + CalculatePriority() + "] " + TypeName() + " - " + Location
                   + " - " + PeopleCount + " people - " + Status;
        }
    }
}
