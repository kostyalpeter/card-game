using System.Collections.Generic;

[System.Serializable]
public class Save
{
    public float playerHp;
    public int Gold;
    public float EnemyHp;
    public int PlayerLevel;
    public int Set;
    public float Time;
    public List<string> CardOrder = new List<string>();
    public bool damageBoost;
    public bool watered;
    public bool oiled;
    public bool LessDamaged;
    public bool Shield;
    public bool Ulty;
    public int Lives;
    public List<CardState> CardStates = new List<CardState>();
}

[System.Serializable]
public class CardState
{
    public string name;
    public bool locked;
    public int level;
    public int upgrade;
}