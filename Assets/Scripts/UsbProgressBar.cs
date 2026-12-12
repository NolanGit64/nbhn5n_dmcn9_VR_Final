using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using TMPro;
using UnityEngine.UI;

public class UsbProgressBar : MonoBehaviour
{
    [SerializeField] private TMP_Text barDisplay;
    [SerializeField] private string barCharacter = " "; // make sure it displays in TMP
    [SerializeField] private List<string> requiredTags = new List<string> { "USB-Cyan", "USB-Yellow", "USB-Magenta", "USB-Black" };
    [Header("Teleport When Full")]
    [SerializeField] private TeleportationProvider teleportationProvider;
    [SerializeField] private Vector3 teleportPosition;
    [SerializeField] private float teleportDelay = 2f;
    [SerializeField] private TMP_Text EscapePodText;
    [SerializeField] private Image EscapePodTextBG;

    private HashSet<string> detectedTags = new HashSet<string>();

    private void Start()
    {
        UpdateDisplay();
    }

    // Hook up to a UsbDetector's On Enter event (Dynamic Collider)
    public void AddBar(Collider usb)
    {
        if (!requiredTags.Contains(usb.tag))
        {
            return;
        }

        detectedTags.Add(usb.tag);
        UpdateDisplay();

        if (detectedTags.Count == requiredTags.Count)
        {
            EscapePodText.text = "Escape Pod: Available";
            EscapePodTextBG.color = Color.cyan;
            Invoke(nameof(Teleport), teleportDelay);
        }
    }

    // Hook up to a UsbDetector's On Exit event (Dynamic Collider)
    public void RemoveBar(Collider usb)
    {
        detectedTags.Remove(usb.tag);
        UpdateDisplay();

        // Stops a pending teleport if a USB is pulled out during the delay
        CancelInvoke(nameof(Teleport));
    }

    private void Teleport()
    {
        TeleportRequest request = new TeleportRequest()
        {
            destinationPosition = teleportPosition,
            matchOrientation = MatchOrientation.None,
            requestTime = Time.time
        };

        teleportationProvider.QueueTeleportRequest(request);
    }

    private void UpdateDisplay()
    {
        string bars = "";

        for (int i = 0; i < detectedTags.Count; i++)
        {
            bars += barCharacter;
        }

        barDisplay.text = bars;
    }
}
