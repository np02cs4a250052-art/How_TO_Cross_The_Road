using System.Collections;
using UnityEngine;

public class TrafficLightController : MonoBehaviour
{
    [Header("=== Forward Light Renderers ===")]
    public Renderer redLight;
    public Renderer yellowLight;
    public Renderer greenLight;

    [Header("=== Left Light Renderers ===")]
    public Renderer redLightLeft;
    public Renderer yellowLightLeft;
    public Renderer greenLightLeft;

    [Header("=== Timing (seconds) ===")]
    public float greenDuration  = 5f;
    public float yellowDuration = 2f;
    public float redDuration    = 5f;

    [Header("=== Emission Colors ===")]
    public Color redEmission    = new Color(1f, 0f,   0f);
    public Color yellowEmission = new Color(1f, 0.6f, 0f);
    public Color greenEmission  = new Color(0f, 1f,   0f);

    [Range(1f, 10f)]
    public float emissionIntensity = 3f;

    public enum LightState { Red, Yellow, Green }
    private LightState _currentState;
    public LightState CurrentState => _currentState;

    void Start()
    {
        // Auto-find FORWARD lights
        if (redLight    == null) redLight    = FindHaloUnder("TrafficLight_Fwd", "tl_simple_01_red");
        if (yellowLight == null) yellowLight = FindHaloUnder("TrafficLight_Fwd", "tl_simple_01_yellow");
        if (greenLight  == null) greenLight  = FindHaloUnder("TrafficLight_Fwd", "tl_simple_01_green");

        // Auto-find LEFT lights
        if (redLightLeft    == null) redLightLeft    = FindHaloUnder("TrafficLight_Left", "tl_simple_01_red");
        if (yellowLightLeft == null) yellowLightLeft = FindHaloUnder("TrafficLight_Left", "tl_simple_01_yellow");
        if (greenLightLeft  == null) greenLightLeft  = FindHaloUnder("TrafficLight_Left", "tl_simple_01_green");

        EnableEmissionKeyword(redLight);
        EnableEmissionKeyword(yellowLight);
        EnableEmissionKeyword(greenLight);
        EnableEmissionKeyword(redLightLeft);
        EnableEmissionKeyword(yellowLightLeft);
        EnableEmissionKeyword(greenLightLeft);

        SetState(LightState.Red);
        StartCoroutine(TrafficLightCycle());
    }

    IEnumerator TrafficLightCycle()
    {
        while (true)
        {
            SetState(LightState.Red);
            yield return new WaitForSeconds(redDuration);

            SetState(LightState.Green);
            yield return new WaitForSeconds(greenDuration);

            SetState(LightState.Yellow);
            yield return new WaitForSeconds(yellowDuration);
        }
    }

    public void SetState(LightState state)
    {
        _currentState = state;

        // Turn all off
        SetEmission(redLight,       Color.black);
        SetEmission(yellowLight,    Color.black);
        SetEmission(greenLight,     Color.black);
        SetEmission(redLightLeft,   Color.black);
        SetEmission(yellowLightLeft,Color.black);
        SetEmission(greenLightLeft, Color.black);

        switch (state)
        {
            case LightState.Red:
                SetEmission(redLight,     redEmission    * emissionIntensity);
                SetEmission(redLightLeft, redEmission    * emissionIntensity);
                Debug.Log("[TrafficLight] RED");
                break;
            case LightState.Yellow:
                SetEmission(yellowLight,     yellowEmission * emissionIntensity);
                SetEmission(yellowLightLeft, yellowEmission * emissionIntensity);
                Debug.Log("[TrafficLight] YELLOW");
                break;
            case LightState.Green:
                SetEmission(greenLight,     greenEmission  * emissionIntensity);
                SetEmission(greenLightLeft, greenEmission  * emissionIntensity);
                Debug.Log("[TrafficLight] GREEN");
                break;
        }
    }

    void SetEmission(Renderer rend, Color color)
    {
        if (rend == null) return;
        rend.material.SetColor("_EmissionColor", color);
        if (color == Color.black)
            rend.material.DisableKeyword("_EMISSION");
        else
            rend.material.EnableKeyword("_EMISSION");
    }

    void EnableEmissionKeyword(Renderer rend)
    {
        if (rend == null) return;
        rend.material.EnableKeyword("_EMISSION");
    }

    // Finds a named child under a specific parent name
    Renderer FindHaloUnder(string parentName, string childName)
    {
        Transform parent = FindDeep(transform, parentName);
        if (parent == null)
        {
            Debug.LogWarning($"[TrafficLight] Could not find parent '{parentName}'");
            return null;
        }
        Transform child = FindDeep(parent, childName);
        if (child == null)
        {
            Debug.LogWarning($"[TrafficLight] Could not find '{childName}' under '{parentName}'");
            return null;
        }
        return child.GetComponent<Renderer>();
    }

    Transform FindDeep(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name) return child;
            Transform result = FindDeep(child, name);
            if (result != null) return result;
        }
        return null;
    }
}