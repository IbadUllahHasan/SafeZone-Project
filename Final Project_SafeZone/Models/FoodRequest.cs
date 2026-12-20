using System;

namespace Final_Project_SafeZone
{
    public class FoodRequest : HelpRequest
    {
        public FoodRequest(Citizen owner, string location, int people, bool children)
            : base(owner, location, people, children) { }

        public FoodRequest(Citizen owner, string location, int people)
            : base(owner, location, people) { }

        public override string TypeName() { return "Food"; }

        public override int CalculatePriority()
        {
            int score = 20 + PeopleCount * 2;
            if (ChildrenInvolved) score += 10;
            return score;
        }
    }
}
