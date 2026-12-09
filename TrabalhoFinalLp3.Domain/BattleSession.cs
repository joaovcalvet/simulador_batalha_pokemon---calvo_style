namespace TrabalhoFinalLp3.Domain
{
    public sealed class BattleSession
    {
        public BattleSession()
        {
            Player1 = new PlayerBattleState();
            Player2 = new PlayerBattleState();
            Turn = 1;
        }

        public PlayerBattleState Player1 { get; private set; }
        public PlayerBattleState Player2 { get; private set; }
        public int Player1SelectedMove { get; set; }
        public int Player2SelectedMove { get; set; }
        public int Turn { get; set; }
    }
}
