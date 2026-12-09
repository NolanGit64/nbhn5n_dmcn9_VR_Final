using UnityEngine;

public class ToggleRoom2Lights : MonoBehaviour
{
    public GameObject lights;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ToggleHiddenLights()
    {
        bool active = !(lights.activeSelf);
        lights.SetActive(active);
    }

}
