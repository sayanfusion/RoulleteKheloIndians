
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BetNum : MonoBehaviour
{

    public Image chipImage;
    public int number;
    public TMP_Text numberText;

    public string color;

    public void Inititalize(int _number, string _color)
    {
        number = _number;
        numberText.text = number.ToString();

        color = _color;

        if (_color == "red") chipImage.color = Color.red;
        else if (_color == "black") chipImage.color = Color.black;

    }

}
