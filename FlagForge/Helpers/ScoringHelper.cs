namespace FlagForge.Helpers
{
    public static class ScoringHelper
    {
        // Base points per difficulty (admin may override per challenge in the DB).
        public static int BasePointsFor(string difficulty)
        {
            switch (difficulty)
            {
                case "Easy":   return 100;
                case "Medium": return 250;
                case "Hard":   return 400;
                case "Insane": return 600;
                default:       return 100;
            }
        }

        public const double FirstBloodBonus = 0.15; // +15% to the first solver

        // Points a solver earns. isFirstBlood => base + 15% bonus.
        public static int ComputeAward(int basePoints, bool isFirstBlood)
        {
            if (isFirstBlood)
                return basePoints + (int)(basePoints * FirstBloodBonus);
            return basePoints;
        }
    }
}
