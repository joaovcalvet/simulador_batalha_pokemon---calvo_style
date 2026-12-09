using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TrabalhoFinalLp3.Application.Contracts;
using TrabalhoFinalLp3.Application.Errors;
using TrabalhoFinalLp3.Application.UseCases;
using TrabalhoFinalLp3.Domain;
using TrabalhoFinalLp3.Tests.TestDoubles;

namespace TrabalhoFinalLp3.Tests
{
    [TestClass]
    public class UseCaseTests
    {
        [TestMethod]
        public void GetAvailableMovesUseCase_ReturnsMovesForNamedPokemon()
        {
            var repository = CreateRepository();
            var result = new GetAvailableMovesUseCase(repository).Execute("Bulbasaur");
            Assert.AreEqual(4, result.Count);
        }

        [TestMethod]
        public void GetMoveDescriptionUseCase_ReturnsDescription()
        {
            var repository = CreateRepository();
            Assert.AreEqual("Description 1", new GetMoveDescriptionUseCase(repository).Execute("Move 1"));
        }

        [TestMethod]
        public void PrepareBattleUseCase_PopulatesSessionWithCalculatedStatsAndFreshMoveUses()
        {
            var repository = CreateRepository();
            var session = new BattleSession();
            var prepared = new PrepareBattleUseCase(repository, new FixedRandom(10)).Execute(
                session, "Bulbasaur", 10, new[] { "Move 1", "Move 2", "Move 3", "Move 4" },
                "Bulbasaur", 5, new[] { "Move 4", "Move 3", "Move 2", "Move 1" });

            Assert.AreSame(session, prepared);
            Assert.AreEqual(10, session.Player1.IndividualValue);
            Assert.AreEqual(10, session.Player1.Level);
            Assert.AreEqual(BattleRules.CalculateHp(10, 10, 45), session.Player1.MaximumHp);
            Assert.AreEqual(session.Player1.MaximumHp, session.Player1.CurrentHp);
            Assert.AreEqual(BattleRules.CalculateStat(10, 10, 49), session.Player1.PhysicalAttack);
            Assert.AreEqual("Move 1", session.Player1.Moves[0].Name);
            Assert.AreEqual(5, session.Player1.Moves[0].RemainingUses);
            Assert.AreEqual(1, session.Turn);
        }

        [TestMethod]
        public void PrepareBattleUseCase_RejectsDuplicateMovesWithoutChangingSession()
        {
            var repository = CreateRepository();
            var session = new BattleSession();
            var previousPokemon = session.Player1.Pokemon;
            try
            {
                new PrepareBattleUseCase(repository, new FixedRandom(10)).Execute(
                    session, "Bulbasaur", 10, new[] { "Move 1", "Move 1", "Move 3", "Move 4" },
                    "Bulbasaur", 5, new[] { "Move 1", "Move 2", "Move 3", "Move 4" });
                Assert.Fail("Esperava seleção inválida.");
            }
            catch (InvalidTeamSelectionException) { }
            Assert.AreSame(previousPokemon, session.Player1.Pokemon);
        }

        [TestMethod]
        public void GetAvailableMovesUseCase_ReportsMissingPokemonExplicitly()
        {
            try
            {
                new GetAvailableMovesUseCase(CreateRepository()).Execute("Missing");
                Assert.Fail("Esperava Pokémon ausente.");
            }
            catch (EntityNotFoundException) { }
        }

        private static InMemoryPokemonRepository CreateRepository()
        {
            var repository = new InMemoryPokemonRepository();
            var pokemon = new Pokemon { Id = 1, Name = "Bulbasaur", PrimaryType = "Grass", BaseHp = 45,
                BasePhysicalAttack = 49, BaseSpecialAttack = 65, BasePhysicalDefense = 49,
                BaseSpecialDefense = 65, BaseSpeed = 45 };
            repository.Add(pokemon, new[]
            {
                new Move { Name = "Move 1", Description = "Description 1", MaximumUses = 5 },
                new Move { Name = "Move 2", MaximumUses = 10 },
                new Move { Name = "Move 3", MaximumUses = 15 },
                new Move { Name = "Move 4", MaximumUses = 20 }
            });
            return repository;
        }

        private sealed class FixedRandom : IRandomNumberGenerator
        {
            private readonly int value;
            public FixedRandom(int value) { this.value = value; }
            public int Next(int minimumInclusive, int maximumExclusive)
            {
                if (value < minimumInclusive || value >= maximumExclusive) throw new InvalidOperationException();
                return value;
            }
        }
    }
}
