using UnityEngine;

public class ComboSystem : MonoBehaviour
{
    public static ComboSystem Instance;

    [Header("Settings")]
    public float comboWindow = 0.8f; // seconds to catch next sushi to keep combo

    private int comboCount = 0;
    private float comboTimer = 0f;
    private bool comboActive = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Update()
    {
        if (!comboActive) return;

        comboTimer -= Time.deltaTime;

        // Update the visual timer bar
        float normalized = Mathf.Clamp01(comboTimer / comboWindow);
        UIManager.Instance?.UpdateComboTimer(normalized);

        if (comboTimer <= 0f)
        {
            ResetCombo();
        }
    }

    // Call this every time a sushi is caught
    public int RegisterCatch()
    {
        comboCount++;
        comboTimer = comboWindow;
        comboActive = true;

        int multiplier = Mathf.Min(comboCount, 8); // cap at 8x

        // Play voice line for combos of 2 and above
        if (comboCount >= 2)
            AudioManager.Instance?.PlayComboVoice(comboCount);

        UIManager.Instance?.ShowComboPopup(comboCount);
        return multiplier;
    }

    public void ResetCombo()
    {
        comboCount = 0;
        comboTimer = 0f;
        comboActive = false;
        UIManager.Instance?.HideComboPopup();
    }
}