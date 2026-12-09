using System;
using System.Collections.Generic;
using TrabalhoFinalLp3.Application.Contracts.Repositories;
using TrabalhoFinalLp3.Domain;

namespace TrabalhoFinalLp3.Application.UseCases
{
    public sealed class GetPokemonOptionsUseCase
    {
        private readonly IPokemonRepository repository;

        public GetPokemonOptionsUseCase(IPokemonRepository repository)
        {
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public IReadOnlyList<Pokemon> Execute() { return repository.GetAll(); }
    }
}
