using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class bot_difficulty_selector : MonoBehaviour
{
    public Text difficulty_text;
    public Slider diffslider;
    // Start is called before the first frame update
    void Start()
    {
        diffslider.onValueChanged.AddListener(onevent);
        difficulty_text.text = "Selected difficulty : " + utils.inttodiffstring((int)diffslider.value);
    }
    void onevent(float value)
    {
        difficulty_text.text = "Selected difficulty : " + utils.inttodiffstring((int)value);
    }
}
