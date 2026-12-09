using System;
using System.Collections.Generic;
using System.Linq;
using TrabalhoFinalLp3.Application.Contracts.Repositories;
using TrabalhoFinalLp3.Domain;

namespace TrabalhoFinalLp3.Tests.TestDoubles
{
    public sealed class InMemoryPokemonRepository : IPokemonRepository
    {
        private readonly List<Pokemon> pokemon = new List<Pokemon>();
        private readonly Dictionary<int, List<Move>> movesByPokemonId = new Dictionary<int, List<Move>>();

        public void Add(Pokemon item, IEnumerable<Move> availableMoves)
        {
            pokemon.Add(item);
            movesByPokemonId[item.Id] = availableMoves.ToList();
        }

        public IReadOnlyList<Pokemon> GetAll()
        {
            return pokemon.ToList();
        }

        public Pokemon FindByName(string name)
        {
            return pokemon.FirstOrDefault(item => string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public IReadOnlyList<Move> GetAvailableMoves(Pokemon item)
        {
            List<Move> moves;
            return movesByPokemonId.TryGetValue(item.Id, out moves) ? moves.ToList() : new List<Move>();
        }

        public Move FindMoveByName(string name)
        {
            return movesByPokemonId.Values
                .SelectMany(items => items)
                .FirstOrDefault(item => string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
