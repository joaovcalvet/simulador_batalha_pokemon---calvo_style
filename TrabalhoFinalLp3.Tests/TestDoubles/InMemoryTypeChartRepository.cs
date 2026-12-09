using System;
using System.Collections.Generic;
using TrabalhoFinalLp3.Application.Contracts.Repositories;

namespace TrabalhoFinalLp3.Tests.TestDoubles
{
    public sealed class InMemoryTypeChartRepository : ITypeChartRepository
    {
        private readonly Dictionary<string, TypeEffectivenessCounts> relationships = new Dictionary<string, TypeEffectivenessCounts>(StringComparer.OrdinalIgnoreCase);

        public void Add(string attackType, string defenderType1, string defenderType2, TypeEffectivenessCounts counts)
        {
            relationships[BuildKey(attackType, defenderType1, defenderType2)] = counts;
        }

        public TypeEffectivenessCounts GetRelationshipCounts(string attackType, string defenderType1, string defenderType2)
        {
            TypeEffectivenessCounts counts;
            return relationships.TryGetValue(BuildKey(attackType, defenderType1, defenderType2), out counts)
                ? counts
                : new TypeEffectivenessCounts(0, 0, 0);
        }

        private static string BuildKey(string attackType, string defenderType1, string defenderType2)
        {
            return attackType + "\0" + defenderType1 + "\0" + defenderType2;
        }
    }
}
