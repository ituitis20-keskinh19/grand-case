[System.Serializable]
public class PlayerData 
{
    public string id;
    public string nickname;
    public int score;
    
    [System.NonSerialized] public int rank;
}