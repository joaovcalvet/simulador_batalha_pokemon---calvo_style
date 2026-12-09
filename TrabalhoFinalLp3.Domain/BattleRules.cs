using System;

namespace TrabalhoFinalLp3.Domain
{
    public static class BattleRules
    {
        public static int CalculateStat(double individualValue, double level, double baseStat)
        {
            double levelBonus = 0;
            if (level > 1)
            {
                levelBonus = baseStat;
                levelBonus *= 0.010 * level;
            }

            double individualValueRate;
            if (individualValue == 0)
                individualValueRate = 0;
            else if (individualValue > 0 && individualValue < 16)
                individualValueRate = 0.001;
            else if (individualValue > 15 && individualValue < 26)
                individualValueRate = 0.005;
            else if (individualValue > 25 && individualValue < 31)
                individualValueRate = 0.01;
            else
                individualValueRate = 0.02;

            double individualValueBonus = baseStat * individualValueRate * level;
            return Convert.ToInt32(baseStat + individualValueBonus + levelBonus);
        }

        public static int CalculateHp(double individualValue, double level, decimal baseHp)
        {
            double levelBonus = 0;
            if (level > 1)
            {
                levelBonus = Convert.ToDouble(baseHp);
                levelBonus *= 0.030 * level;
            }

            double individualValueRate;
            if (individualValue == 0)
                individualValueRate = 0;
            else if (individualValue > 0 && individualValue < 16)
                individualValueRate = 0.005;
            else if (individualValue > 15 && individualValue < 26)
                individualValueRate = 0.01;
            else if (individualValue > 25 && individualValue < 31)
                individualValueRate = 0.015;
            else
                individualValueRate = 0.025;

            double individualValueBonus = Convert.ToDouble(baseHp) * individualValueRate * level;
            return Convert.ToInt32(Convert.ToDouble(baseHp) + individualValueBonus + levelBonus);
        }

        public static int DetermineOrder(int player1Priority, int player2Priority, int player1Speed, int player2Speed, int tieBreak)
        {
            if (player1Priority > player2Priority)
                return 1;
            if (player2Priority > player1Priority)
                return 2;
            if (player1Speed > player2Speed)
                return 1;
            if (player2Speed > player1Speed)
                return 2;
            return tieBreak;
        }

        public static decimal CalculateTypeEffectiveness(int immunityCount, int resistanceCount, int weaknessCount)
        {
            if (immunityCount >= 1)
                return 0;

            int multiplier = 1;
            if (resistanceCount == 1)
                multiplier = -1;
            else if (resistanceCount > 1)
                return 0.25m;

            if (weaknessCount == 1)
                multiplier += 1;
            else if (weaknessCount > 1)
                return 4;

            return multiplier == -1 ? 0.5m : multiplier;
        }

        public static DamageResult CalculateDamage(
            decimal level,
            string attackerType1,
            string attackerType2,
            string moveType,
            decimal attack,
            decimal defense,
            decimal movePower,
            decimal attackModifier,
            decimal defenseModifier,
            decimal typeEffectiveness,
            int criticalRoll,
            int varianceRoll)
        {
            decimal stab = moveType == attackerType1 || moveType == attackerType2 ? 1.5m : 1m;
            decimal critical = criticalRoll <= 7 ? 2m : 1m;
            decimal variance = varianceRoll / 100m;
            decimal levelFactor = ((level * 2m) + 10m) / 250m;
            decimal adjustedAttack = attack * attackModifier;
            decimal adjustedDefense = defense * defenseModifier;
            decimal damage = (levelFactor * (adjustedAttack / adjustedDefense) * movePower + 2m)
                * stab * (typeEffectiveness * critical) * variance;

            return new DamageResult(damage, criticalRoll <= 7);
        }

        public static decimal CalculateStageModifier(int stage)
        {
            decimal numerator = 2m;
            decimal denominator = 2m;
            if (stage < 0)
                denominator = stage * -1 + 2;
            else if (stage > 0)
                numerator = stage + 2;
            return numerator / denominator;
        }
    }

    public sealed class DamageResult
    {
        public DamageResult(decimal damage, bool isCritical)
        {
            Damage = damage;
            IsCritical = isCritical;
        }

        public decimal Damage { get; private set; }
        public bool IsCritical { get; private set; }
    }
}
