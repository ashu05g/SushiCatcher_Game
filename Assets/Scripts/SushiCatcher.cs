using UnityEngine;

public class SushiCatcher : MonoBehaviour
{
    [Header("Chopstick")]
    public GameObject chopstickPrefab;

    [Header("Throw Position")]
    public Transform throwOrigin;

    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ThrowChopstick();
        }
    }

    void ThrowChopstick()
    {
        Vector3 mouseScreen = Input.mousePosition;
        mouseScreen.z = Mathf.Abs(mainCam.transform.position.z);
        Vector3 clickWorldPos = mainCam.ScreenToWorldPoint(mouseScreen);
        clickWorldPos.z = 0f;

        GameObject chopstick = Instantiate(
            chopstickPrefab,
            throwOrigin.position,
            Quaternion.identity
        );

        // Play whoosh on throw
        AudioManager.Instance?.PlayThrow();

        ChopstickProjectile proj = chopstick.GetComponent<ChopstickProjectile>();
        if (proj != null)
            proj.LaunchToward(clickWorldPos);
    }
}