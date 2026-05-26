using UnityEngine;

public enum SushiType
{
    Common,
    Rare,
    Danger
}

public class SushiData : MonoBehaviour
{
    public SushiType sushiType = SushiType.Common;

    public int GetPoints()
    {
        switch (sushiType)
        {
            case SushiType.Rare: return 3;
            case SushiType.Danger: return -1; // penalty
            case SushiType.Common:
            default: return 1;
        }
    }
}