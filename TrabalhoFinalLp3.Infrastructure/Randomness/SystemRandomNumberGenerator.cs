using System;
using TrabalhoFinalLp3.Application.Contracts;

namespace TrabalhoFinalLp3.Infrastructure.Randomness
{
    public sealed class SystemRandomNumberGenerator : IRandomNumberGenerator
    {
        private readonly Random random = new Random();
        public int Next(int minimumInclusive, int maximumExclusive)
        {
            return random.Next(minimumInclusive, maximumExclusive);
        }
    }
}
