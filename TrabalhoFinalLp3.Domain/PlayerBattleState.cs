using System.Collections.Generic;

namespace TrabalhoFinalLp3.Domain
{
    public sealed class PlayerBattleState
    {
        public PlayerBattleState()
        {
            Pokemon = new Pokemon();
            Moves = new List<Move>
            {
                new Move(), new Move(), new Move(), new Move()
            };
        }

        public Pokemon Pokemon { get; set; }
        public List<Move> Moves { get; private set; }
        public int IndividualValue { get; set; }
        public decimal MaximumHp { get; set; }
        public decimal CurrentHp { get; set; }
        public int AttackStage { get; set; }
        public int DefenseStage { get; set; }
        public int SleepTurnsRemaining { get; set; }
        public bool IsBurned { get; set; }
        public bool IsParalyzed { get; set; }
        public bool IsSleeping { get; set; }
    }
}
