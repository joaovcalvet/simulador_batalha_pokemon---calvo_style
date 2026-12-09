using Microsoft.VisualStudio.TestTools.UnitTesting;
using TrabalhoFinalLp3.Domain;

namespace TrabalhoFinalLp3.Tests
{
    [TestClass]
    public class BattleRulesTests
    {
        [TestMethod]
        public void CalculateStat_PreservesLevelAndIndividualValueBands()
        {
            Assert.AreEqual(100, BattleRules.CalculateStat(0, 1, 100));
            Assert.AreEqual(111, BattleRules.CalculateStat(1, 10, 100));
            Assert.AreEqual(115, BattleRules.CalculateStat(16, 10, 100));
            Assert.AreEqual(120, BattleRules.CalculateStat(26, 10, 100));
            Assert.AreEqual(130, BattleRules.CalculateStat(31, 10, 100));
        }

        [TestMethod]
        public void CalculateHp_PreservesLevelAndIndividualValueBands()
        {
            Assert.AreEqual(100, BattleRules.CalculateHp(0, 1, 100));
            Assert.AreEqual(135, BattleRules.CalculateHp(1, 10, 100));
            Assert.AreEqual(140, BattleRules.CalculateHp(16, 10, 100));
            Assert.AreEqual(145, BattleRules.CalculateHp(26, 10, 100));
            Assert.AreEqual(155, BattleRules.CalculateHp(31, 10, 100));
        }

        [TestMethod]
        public void DetermineOrder_UsesPriorityThenSpeedThenTieBreak()
        {
            Assert.AreEqual(1, BattleRules.DetermineOrder(2, 1, 10, 90, 2));
            Assert.AreEqual(2, BattleRules.DetermineOrder(1, 1, 10, 90, 1));
            Assert.AreEqual(1, BattleRules.DetermineOrder(1, 1, 90, 10, 2));
            Assert.AreEqual(2, BattleRules.DetermineOrder(1, 1, 10, 10, 2));
        }

        [TestMethod]
        public void CalculateTypeEffectiveness_PreservesChartCountRules()
        {
            Assert.AreEqual(0m, BattleRules.CalculateTypeEffectiveness(1, 0, 0));
            Assert.AreEqual(0.5m, BattleRules.CalculateTypeEffectiveness(0, 1, 0));
            Assert.AreEqual(0.25m, BattleRules.CalculateTypeEffectiveness(0, 2, 0));
            Assert.AreEqual(2m, BattleRules.CalculateTypeEffectiveness(0, 0, 1));
            Assert.AreEqual(4m, BattleRules.CalculateTypeEffectiveness(0, 0, 2));
            Assert.AreEqual(0m, BattleRules.CalculateTypeEffectiveness(0, 1, 1));
        }

        [TestMethod]
        public void CalculateDamage_PreservesStabCriticalAndVarianceMultipliers()
        {
            DamageResult ordinary = CalculateDamage("Water", 8, 100, 1m);
            DamageResult stab = CalculateDamage("Fire", 8, 100, 1m);
            DamageResult critical = CalculateDamage("Water", 7, 100, 1m);
            DamageResult minimumVariance = CalculateDamage("Water", 8, 85, 1m);

            Assert.AreEqual(24m, ordinary.Damage);
            Assert.IsFalse(ordinary.IsCritical);
            Assert.AreEqual(36m, stab.Damage);
            Assert.AreEqual(48m, critical.Damage);
            Assert.IsTrue(critical.IsCritical);
            Assert.AreEqual(20.4m, minimumVariance.Damage);
        }

        [TestMethod]
        public void CalculateStageModifier_PreservesStageRatios()
        {
            Assert.AreEqual(0.25m, BattleRules.CalculateStageModifier(-6));
            Assert.AreEqual(2m / 3m, BattleRules.CalculateStageModifier(-1));
            Assert.AreEqual(1m, BattleRules.CalculateStageModifier(0));
            Assert.AreEqual(1.5m, BattleRules.CalculateStageModifier(1));
            Assert.AreEqual(4m, BattleRules.CalculateStageModifier(6));
        }

        [TestMethod]
        public void BattleSession_HoldsIndependentPlayerAndTurnState()
        {
            BattleSession first = new BattleSession();
            BattleSession second = new BattleSession();
            first.Player1.CurrentHp = 12;
            first.Player1.Moves[0].RemainingUses = 3;
            first.Player1SelectedMove = 2;
            first.Turn = 2;

            Assert.AreEqual(4, first.Player1.Moves.Count);
            Assert.AreEqual(0m, second.Player1.CurrentHp);
            Assert.AreEqual(0, second.Player1.Moves[0].RemainingUses);
            Assert.AreEqual(0, second.Player1SelectedMove);
            Assert.AreEqual(1, second.Turn);
        }

        private static DamageResult CalculateDamage(string moveType, int criticalRoll, int varianceRoll, decimal typeEffectiveness)
        {
            return BattleRules.CalculateDamage(
                50,
                "Fire",
                "",
                moveType,
                100m,
                100m,
                50m,
                1m,
                1m,
                typeEffectiveness,
                criticalRoll,
                varianceRoll);
        }
    }
}
