using Microsoft.VisualStudio.TestTools.UnitTesting;
using TrabalhoFinalLp3.Application.Contracts.Repositories;
using TrabalhoFinalLp3.Domain;
using TrabalhoFinalLp3.Tests.TestDoubles;

namespace TrabalhoFinalLp3.Tests
{
    [TestClass]
    public class InMemoryRepositoryTests
    {
        [TestMethod]
        public void PokemonRepository_ReturnsSeededPokemonAndMovesWithoutDatabase()
        {
            var repository = new InMemoryPokemonRepository();
            var pokemon = new Pokemon { Id = 25, Name = "Pikachu" };
            var move = new Move { Name = "Thunderbolt", Description = "Ataque elétrico" };
            repository.Add(pokemon, new[] { move });

            Assert.AreEqual(1, repository.GetAll().Count);
            Assert.AreSame(pokemon, repository.FindByName("pikachu"));
            Assert.AreSame(move, repository.FindMoveByName("Thunderbolt"));
            Assert.AreEqual("Ataque elétrico", repository.GetAvailableMoves(pokemon)[0].Description);
        }

        [TestMethod]
        public void TypeChartRepository_ReturnsConfiguredCountsAndEmptyCountsByDefault()
        {
            var repository = new InMemoryTypeChartRepository();
            var configured = new TypeEffectivenessCounts(0, 1, 0);
            repository.Add("Fire", "Grass", "", configured);

            Assert.AreSame(configured, repository.GetRelationshipCounts("fire", "grass", ""));
            Assert.AreEqual(0, repository.GetRelationshipCounts("Water", "Fire", "").ImmunityCount);
        }
    }
}
