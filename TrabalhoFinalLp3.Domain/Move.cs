namespace TrabalhoFinalLp3.Domain
{
    public sealed class Move
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string ImagePath { get; set; }
        public string Effect { get; set; }
        public string EffectMagnitude { get; set; }
        public int Category { get; set; }
        public int Power { get; set; }
        public int Accuracy { get; set; }
        public int Priority { get; set; }
        public int MaximumUses { get; set; }
        public int RemainingUses { get; set; }
    }
}
