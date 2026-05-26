using UnityEngine;

public class ChopstickSnap : MonoBehaviour
{
    public Transform stickA;
    public Transform stickB;

    public float snapSpeed = 15f;
    public float closedDistance = 0.02f;
    public float openDistance = 0.15f;

    private bool isClosing = true;

    void Update()
    {
        float targetX = isClosing ? closedDistance : openDistance;

        // Move both sticks toward target
        float currentA = stickA.localPosition.x;
        float newA = Mathf.MoveTowards(currentA, -targetX, snapSpeed * Time.deltaTime);
        stickA.localPosition = new Vector3(newA, stickA.localPosition.y, stickA.localPosition.z);

        float currentB = stickB.localPosition.x;
        float newB = Mathf.MoveTowards(currentB, targetX, snapSpeed * Time.deltaTime);
        stickB.localPosition = new Vector3(newB, stickB.localPosition.y, stickB.localPosition.z);

        // Once closed, start opening
        if (isClosing && Mathf.Abs(newA - (-targetX)) < 0.01f)
        {
            isClosing = false;
        }
    }
}