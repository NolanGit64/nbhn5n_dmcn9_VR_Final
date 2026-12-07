using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Keypad : MonoBehaviour
{
    [SerializeField] private TMP_Text codeDisplay;

    // Hook up to a button event and type the button's number in the event field
    public void AddNumber(int number)
    {
        codeDisplay.text += number.ToString();
    }

    public void ClearDisplay()
    {
        codeDisplay.text = "";
    }
}
