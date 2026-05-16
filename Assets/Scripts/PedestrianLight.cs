using System.Collections;
using UnityEngine;

public class PedestrianLight : MonoBehaviour
{
    [Header("=== Assign The Light Renderer ===")]
    public Renderer lightRenderer;

    [Header("=== Material Index ===")]
    public int redMaterialIndex   = 0; // change after checking console
    public int greenMaterialIndex = 1; // change after checking console

    [Header("=== Timing (seconds) ===")]
    public float redDuration    = 7f;
    public float greenDuration  = 5f;
    public float blinkDuration  = 3f;
    public float blinkInterval  = 0.4f;

    [Header("=== Colors ===")]
    public Color redEmission   = new Color(1f, 0f, 0f);
    public Color greenEmission = new Color(0f, 1f, 0f);

    [Range(1f, 10f)]
    public float emissionIntensity = 3f;

    // State
    public enum LightState { Red, Green }
    public LightState CurrentState { get; private set; }

    void Start()
    {
        // Auto find renderer if not assigned
        if (lightRenderer == null)
            lightRenderer = GetComponent<Renderer>();

        if (lightRenderer == null)
        {
            Debug.LogWarning("[PedLight] No Renderer found!");
            return;
        }

        // Print all materials to console so you know the index
        Debug.Log($"[PedLight] Total materials: {lightRenderer.materials.Length}");
        for (int i = 0; i < lightRenderer.materials.Length; i++)
            Debug.Log($"  [{i}] {lightRenderer.materials[i].name}");

        // Enable emission on all materials
        foreach (var mat in lightRenderer.materials)
            mat.EnableKeyword("_EMISSION");

        StartCoroutine(LightCycle());
    }

    IEnumerator LightCycle()
    {
        while (true)
        {
            // RED
            SetState(LightState.Red);
            yield return new WaitForSeconds(redDuration);

            // GREEN
            SetState(LightState.Green);
            yield return new WaitForSeconds(greenDuration);

            // BLINKING GREEN
            yield return StartCoroutine(BlinkGreen());
        }
    }

    IEnumerator BlinkGreen()
    {
        float elapsed = 0f;
        bool on = true;
        while (elapsed < blinkDuration)
        {
            SetGreenEmission(on ? greenEmission * emissionIntensity : Color.black);
            on = !on;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }
        // Go back to red after blinking
        SetState(LightState.Red);
    }

    void SetState(LightState state)
    {
        CurrentState = state;
        Material[] mats = lightRenderer.materials;

        switch (state)
        {
            case LightState.Red:
                SetMaterialEmission(mats, redMaterialIndex,   redEmission   * emissionIntensity);
                SetMaterialEmission(mats, greenMaterialIndex, Color.black);
                Debug.Log("[PedLight] RED");
                break;

            case LightState.Green:
                SetMaterialEmission(mats, redMaterialIndex,   Color.black);
                SetMaterialEmission(mats, greenMaterialIndex, greenEmission * emissionIntensity);
                Debug.Log("[PedLight] GREEN");
                break;
        }
    }

    void SetGreenEmission(Color color)
    {
        Material[] mats = lightRenderer.materials;
        SetMaterialEmission(mats, greenMaterialIndex, color);
    }

    void SetMaterialEmission(Material[] mats, int index, Color color)
    {
        if (index >= mats.Length) return;
        mats[index].SetColor("_EmissionColor", color);
        if (color == Color.black)
            mats[index].DisableKeyword("_EMISSION");
        else
            mats[index].EnableKeyword("_EMISSION");
    }
}