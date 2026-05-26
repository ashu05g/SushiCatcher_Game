using UnityEngine;

public class KillZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        SushiData data = other.GetComponent<SushiData>();
        if (data != null)
        {
            if (data.sushiType != SushiType.Danger)
            {
                GameManager.Instance?.LoseLife();
                ComboSystem.Instance?.ResetCombo(); // break combo on miss
                AudioManager.Instance?.PlayMiss();
            }

            Destroy(other.gameObject);
        }
    }
}