namespace TrabalhoFinalLp3.Application.Contracts
{
    public interface IRandomNumberGenerator
    {
        int Next(int minimumInclusive, int maximumExclusive);
    }
}
