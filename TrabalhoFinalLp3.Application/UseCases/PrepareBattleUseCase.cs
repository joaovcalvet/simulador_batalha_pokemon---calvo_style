using System;
using System.Collections.Generic;
using System.Linq;
using TrabalhoFinalLp3.Application.Contracts;
using TrabalhoFinalLp3.Application.Contracts.Repositories;
using TrabalhoFinalLp3.Application.Errors;
using TrabalhoFinalLp3.Domain;

namespace TrabalhoFinalLp3.Application.UseCases
{
    public sealed class PrepareBattleUseCase
    {
        private const int MovesPerPlayer = 4;
        private readonly IPokemonRepository repository;
        private readonly IRandomNumberGenerator random;

        public PrepareBattleUseCase(IPokemonRepository repository, IRandomNumberGenerator random)
        {
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
            this.random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public BattleSession Execute(BattleSession session, string player1Pokemon, int player1Level,
            IEnumerable<string> player1Moves, string player2Pokemon, int player2Level,
            IEnumerable<string> player2Moves)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            PreparedPlayer player1 = PreparePlayer(player1Pokemon, player1Level, player1Moves);
            PreparedPlayer player2 = PreparePlayer(player2Pokemon, player2Level, player2Moves);

            Apply(session.Player1, player1);
            Apply(session.Player2, player2);
            session.Turn = 1;
            return session;
        }

        private PreparedPlayer PreparePlayer(string pokemonName, int level, IEnumerable<string> selectedMoves)
        {
            if (level < 1) throw new InvalidTeamSelectionException("O nível deve ser maior que zero.");
            var pokemon = repository.FindByName(pokemonName);
            if (pokemon == null) throw new EntityNotFoundException("Pokémon", pokemonName);
            var names = selectedMoves == null ? new List<string>() : selectedMoves.ToList();
            if (names.Count != MovesPerPlayer || names.Any(string.IsNullOrWhiteSpace))
                throw new InvalidTeamSelectionException("Selecione quatro habilidades para cada Pokémon.");
            if (names.Distinct(StringComparer.OrdinalIgnoreCase).Count() != MovesPerPlayer)
                throw new InvalidTeamSelectionException("As habilidades selecionadas devem ser diferentes.");

            var available = repository.GetAvailableMoves(pokemon);
            var moves = new List<Move>();
            foreach (string name in names)
            {
                var move = available.FirstOrDefault(item => string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase));
                if (move == null) throw new EntityNotFoundException("Habilidade disponível", name);
                moves.Add(CloneMove(move));
            }

            int iv = random.Next(1, 32);
            return new PreparedPlayer
            {
                Pokemon = pokemon, Moves = moves, IndividualValue = iv, Level = level,
                MaximumHp = BattleRules.CalculateHp(iv, level, pokemon.BaseHp)
            };
        }

        private static void Apply(PlayerBattleState state, PreparedPlayer prepared)
        {
            state.Pokemon = prepared.Pokemon;
            state.Moves.Clear();
            state.Moves.AddRange(prepared.Moves);
            state.IndividualValue = prepared.IndividualValue;
            state.Level = prepared.Level;
            state.MaximumHp = prepared.MaximumHp;
            state.CurrentHp = prepared.MaximumHp;
            state.PhysicalAttack = BattleRules.CalculateStat(prepared.IndividualValue, prepared.Level, prepared.Pokemon.BasePhysicalAttack);
            state.SpecialAttack = BattleRules.CalculateStat(prepared.IndividualValue, prepared.Level, prepared.Pokemon.BaseSpecialAttack);
            state.PhysicalDefense = BattleRules.CalculateStat(prepared.IndividualValue, prepared.Level, prepared.Pokemon.BasePhysicalDefense);
            state.SpecialDefense = BattleRules.CalculateStat(prepared.IndividualValue, prepared.Level, prepared.Pokemon.BaseSpecialDefense);
            state.Speed = BattleRules.CalculateStat(prepared.IndividualValue, prepared.Level, prepared.Pokemon.BaseSpeed);
            state.IsBurned = false;
            state.IsParalyzed = false;
            state.IsSleeping = false;
            state.SleepTurnsRemaining = 0;
        }

        private static Move CloneMove(Move move)
        {
            return new Move { Name = move.Name, Description = move.Description, Type = move.Type,
                ImagePath = move.ImagePath, Effect = move.Effect, EffectMagnitude = move.EffectMagnitude,
                Category = move.Category, Power = move.Power, Accuracy = move.Accuracy, Priority = move.Priority,
                MaximumUses = move.MaximumUses, RemainingUses = move.MaximumUses };
        }

        private sealed class PreparedPlayer
        {
            public Pokemon Pokemon; public List<Move> Moves; public int IndividualValue; public int Level; public int MaximumHp;
        }
    }
}
