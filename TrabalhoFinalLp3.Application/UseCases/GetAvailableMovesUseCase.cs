using System;
using System.Collections.Generic;
using TrabalhoFinalLp3.Application.Contracts.Repositories;
using TrabalhoFinalLp3.Application.Errors;
using TrabalhoFinalLp3.Domain;

namespace TrabalhoFinalLp3.Application.UseCases
{
    public sealed class GetAvailableMovesUseCase
    {
        private readonly IPokemonRepository repository;

        public GetAvailableMovesUseCase(IPokemonRepository repository)
        {
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public IReadOnlyList<Move> Execute(string pokemonName)
        {
            Pokemon pokemon = repository.FindByName(pokemonName);
            if (pokemon == null)
                throw new EntityNotFoundException("Pokémon", pokemonName);
            return repository.GetAvailableMoves(pokemon);
        }
    }
}
