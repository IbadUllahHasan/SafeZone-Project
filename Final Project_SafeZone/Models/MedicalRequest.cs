using System;

namespace Final_Project_SafeZone
{
    public class MedicalRequest : HelpRequest
    {
        public MedicalRequest(Citizen owner, string location, int people, bool children)
            : base(owner, location, people, children) { }

        public MedicalRequest(Citizen owner, string location, int people)
            : base(owner, location, people) { }

        public override string TypeName() { return "Medical"; }

        public override int CalculatePriority()
        {
            int score = 50 + PeopleCount * 5;
            if (ChildrenInvolved) score += 20;
            return score;
        }
    }
}
