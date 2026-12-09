namespace TrabalhoFinalLp3.Application.Contracts.Repositories
{
    public interface ITypeChartRepository
    {
        TypeEffectivenessCounts GetRelationshipCounts(string attackType, string defenderType1, string defenderType2);
    }
}
