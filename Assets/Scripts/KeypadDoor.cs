using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KeypadDoor : MonoBehaviour
{
    [SerializeField] private TMP_Text codeInput;
    [SerializeField] private string correctCode = "1234";
    [SerializeField] private float openHeight = 2f;
    [SerializeField] private float openSpeed = 1f;

    private Transform doorSection1;
    private Transform doorSection2;

    private Vector3 leftDoorOpenPosition;
    private Vector3 rightDoorOpenPosition;

    private bool isOpen = false;

    private void Start()
    {
        doorSection1 = transform.Find("Object326");
        doorSection2 = transform.Find("Object327");
    }

    public void CheckCode()
    {
        if (isOpen)
        {
            return;
        }

        if (codeInput.text == correctCode)
        {
            leftDoorOpenPosition = doorSection1.position + Vector3.up * openHeight;
            rightDoorOpenPosition = doorSection2.position + Vector3.up * openHeight;
            isOpen = true;
        }
    }

    private void Update()
    {
        if (!isOpen)
        {
            return;
        }

        float step = openSpeed * Time.deltaTime;
        doorSection1.position = Vector3.MoveTowards(doorSection1.position, leftDoorOpenPosition, step);
        doorSection2.position = Vector3.MoveTowards(doorSection2.position, rightDoorOpenPosition, step);
    }
}
