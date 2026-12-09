using System;
using TrabalhoFinalLp3.Application.Contracts.Repositories;
using TrabalhoFinalLp3.Application.Errors;

namespace TrabalhoFinalLp3.Application.UseCases
{
    public sealed class GetMoveDescriptionUseCase
    {
        private readonly IPokemonRepository repository;

        public GetMoveDescriptionUseCase(IPokemonRepository repository)
        {
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public string Execute(string moveName)
        {
            var move = repository.FindMoveByName(moveName);
            if (move == null)
                throw new EntityNotFoundException("Habilidade", moveName);
            return move.Description;
        }
    }
}
