using UnityEngine;
using System.Collections;

public class ChopstickProjectile : MonoBehaviour
{
    [Header("Movement")]
    public float flySpeed = 18f;

    [Header("Fade")]
    public float fadeDuration = 0.5f;
    public float stickDuration = 0.2f;
    [Header("VFX")]
    public GameObject hitVFXPrefab;
    private Vector3 flyDirection;
    private bool isFlying = true;
    private bool hasStabbed = false;

    public void LaunchToward(Vector3 targetWorldPos)
    {
        flyDirection = (targetWorldPos - transform.position).normalized;

        // Point chopstick tip in direction of travel
        transform.up = flyDirection;
    }

    void Update()
    {
        if (!isFlying) return;

        // Fly straight in the launch direction -- no homing
        transform.position += flyDirection * flySpeed * Time.deltaTime;

        // Self-destroy if it flies off screen without hitting anything
        if (transform.position.y > 15f || transform.position.y < -12f ||
            Mathf.Abs(transform.position.x) > 15f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasStabbed) return;

        // Check if we hit a sushi (by layer name)
        if (other.gameObject.layer == LayerMask.NameToLayer("Sushi"))
        {
            Stab(other.transform);
        }
    }

    void Stab(Transform sushi)
    {
        hasStabbed = true;
        isFlying = false;
        AudioManager.Instance?.PlayHit();
        if (hitVFXPrefab != null)
        {
            GameObject vfx = Instantiate(hitVFXPrefab, sushi.position, Quaternion.identity);
            Destroy(vfx, 1f); // clean up after particle finishes
        }
        // Get combo multiplier first
        int multiplier = ComboSystem.Instance != null
            ? ComboSystem.Instance.RegisterCatch()
            : 1;

        // Read base point value from sushi
        SushiData data = sushi.GetComponent<SushiData>();
        if (data != null)
        {
            int points = data.GetPoints() * multiplier;
            GameManager.Instance?.AddPoints(points);
        }

        // Parent chopstick to sushi
        transform.SetParent(sushi);

        // Freeze sushi physics
        Rigidbody rb = sushi.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        StartCoroutine(FadeAndDestroy(sushi));
    }

    IEnumerator FadeAndDestroy(Transform sushi)
    {
        yield return new WaitForSeconds(stickDuration);

        Renderer[] allRenderers = sushi.GetComponentsInChildren<Renderer>();

        // Set all materials to transparent mode
        foreach (Renderer r in allRenderers)
            foreach (Material mat in r.materials)
                SetMaterialTransparent(mat);

        // Also set chopstick renderers
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            foreach (Material mat in r.materials)
                SetMaterialTransparent(mat);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);

            foreach (Renderer r in allRenderers)
            {
                foreach (Material mat in r.materials)
                {
                    if (mat.HasProperty("_BaseColor"))
                    {
                        Color c = mat.GetColor("_BaseColor");
                        c.a = alpha;
                        mat.SetColor("_BaseColor", c);
                    }
                }
            }

            // Fade chopstick too
            foreach (Renderer r in GetComponentsInChildren<Renderer>())
            {
                foreach (Material mat in r.materials)
                {
                    if (mat.HasProperty("_BaseColor"))
                    {
                        Color c = mat.GetColor("_BaseColor");
                        c.a = alpha;
                        mat.SetColor("_BaseColor", c);
                    }
                }
            }

            yield return null;
        }

        Destroy(sushi.gameObject);
    }

    void SetMaterialTransparent(Material mat)
    {
        mat.SetFloat("_Surface", 1);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = 3000;
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.EnableKeyword("_ALPHABLEND_ON");
    }
}