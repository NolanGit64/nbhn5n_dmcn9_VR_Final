using System;
using UnityEngine;
using UnityEngine.Events;

public class UsbDetector : MonoBehaviour
{
    public string requiredTag = string.Empty;

    [Serializable] public class TriggerEvent : UnityEvent<Collider> { }

    // When the object enters a collision
    public TriggerEvent OnEnter = new TriggerEvent();

    // When the object exits a collision
    public TriggerEvent OnExit = new TriggerEvent();

    private int usbCollidersInside = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (!CanTrigger(other.gameObject))
            return;

        usbCollidersInside++;

        if (usbCollidersInside == 1)
            OnEnter?.Invoke(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!CanTrigger(other.gameObject))
            return;

        usbCollidersInside--;

        if (usbCollidersInside == 0)
            OnExit?.Invoke(other);
    }

    private bool CanTrigger(GameObject otherGameObject)
    {
        if (requiredTag != string.Empty)
        {
            return otherGameObject.CompareTag(requiredTag);
        }
        else
        {
            return true;
        }
    }

    private void OnValidate()
    {
        if (TryGetComponent(out Collider collider))
            collider.isTrigger = true;
    }
}
