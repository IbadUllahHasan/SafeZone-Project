using System;

namespace Final_Project_SafeZone
{
    public class ShelterRequest : HelpRequest
    {
        public ShelterRequest(Citizen owner, string location, int people, bool children)
            : base(owner, location, people, children) { }

        public ShelterRequest(Citizen owner, string location, int people)
            : base(owner, location, people) { }

        public override string TypeName() { return "Shelter"; }

        public override int CalculatePriority()
        {
            int score = 30 + PeopleCount * 3;
            if (ChildrenInvolved) score += 15;
            return score;
        }
    }
}
