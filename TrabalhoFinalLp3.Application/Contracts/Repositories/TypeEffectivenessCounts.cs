namespace TrabalhoFinalLp3.Application.Contracts.Repositories
{
    public sealed class TypeEffectivenessCounts
    {
        public TypeEffectivenessCounts(int immunityCount, int resistanceCount, int weaknessCount)
        {
            ImmunityCount = immunityCount;
            ResistanceCount = resistanceCount;
            WeaknessCount = weaknessCount;
        }

        public int ImmunityCount { get; private set; }
        public int ResistanceCount { get; private set; }
        public int WeaknessCount { get; private set; }
    }
}
