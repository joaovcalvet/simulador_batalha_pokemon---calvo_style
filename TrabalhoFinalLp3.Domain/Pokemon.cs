namespace TrabalhoFinalLp3.Domain
{
    public sealed class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PrimaryType { get; set; }
        public string SecondaryType { get; set; }
        public string ImagePath { get; set; }
        public string CryPath { get; set; }
        public int BaseHp { get; set; }
        public int BasePhysicalAttack { get; set; }
        public int BaseSpecialAttack { get; set; }
        public int BasePhysicalDefense { get; set; }
        public int BaseSpecialDefense { get; set; }
        public int BaseSpeed { get; set; }
    }
}
