using UnityEngine;
using TMPro;

public class Keypad : MonoBehaviour
{
    [SerializeField] private TMP_Text codeDisplay;
    public void AddNumber(int number)
    {
        codeDisplay.text += number.ToString();
    }

    public void ClearDisplay()
    {
        codeDisplay.text = "";
    }
}
