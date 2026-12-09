using System.Collections.Generic;
using TrabalhoFinalLp3.Domain;

namespace TrabalhoFinalLp3.Application.Contracts.Repositories
{
    public interface IPokemonRepository
    {
        IReadOnlyList<Pokemon> GetAll();

        Pokemon FindByName(string name);

        IReadOnlyList<Move> GetAvailableMoves(Pokemon pokemon);

        Move FindMoveByName(string name);
    }
}
