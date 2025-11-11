namespace ChernobliGame
{
    public enum ArtifactType
    {
        Голубая_ваагуна,
        Огонь,
        Ночная_фурия,
        Воздух_буря
    }

    public class ArtifactInfo
    {
        public string Name { get; }
        public int BulletResistance { get; } // Пулестойкость
        public int FireResistance { get; }  // Огнеотталкивающая

        public ArtifactInfo(string name, int bulletResistance, int fireResistance)
        {
            Name = name;
            BulletResistance = bulletResistance;
            FireResistance = fireResistance;
        }
    }

    public static class Art
    {
        public static ArtifactInfo[] Artifacts = new ArtifactInfo[]
        {
            new ArtifactInfo("Голубая ваагуна", 3, 0),
            new ArtifactInfo("Огонь", 0, 5),           
            new ArtifactInfo("Ночная фурия", 2, 2),    
            new ArtifactInfo("Воздух - буря", 1, 1)     
        };
    }
}
