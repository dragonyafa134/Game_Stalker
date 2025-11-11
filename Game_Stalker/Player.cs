namespace ChernobliGame
{
    public class Player
    {
        public string Name { get; private set; }
        public string Faction { get; private set; }
        public int Money { get; set; }
        public ArtifactInfo Artifact { get; private set; }

        public Player(string name)
        {
            Name = name;
            Money = 100; 
        }

        public void SetFaction(string faction)
        {
            Faction = faction;
        }

        public void SetArtifact(ArtifactInfo artifact)
        {
            Artifact = artifact;
        }
    }
}

