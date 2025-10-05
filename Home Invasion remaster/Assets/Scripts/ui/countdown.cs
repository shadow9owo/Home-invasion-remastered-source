using UnityEngine;
using UnityEngine.UI;

public class countdown : MonoBehaviour
{
    public Text countdown_txt;
    public int seconds_to_count_down;
    private float timer1 = 1;

    public GameObject endui;

    private void Update()
    {
        if (globalvars.botmatchend) return;
        if (globalvars.dead) return;

        if (seconds_to_count_down - Time.deltaTime <= 0)
        {
            setcountdowntext(0, 0);
            globalvars.botmatchend = true;
            endui.SetActive(true);
            globalvars.ffagameend = true;
            if (globalvars.botdiff != 0)
            {
                globalvars.mp_exp = (int)(globalvars.ffascore);
            }
        }else
        {
            if (timer1 <= 0)
            {
                seconds_to_count_down = seconds_to_count_down - 1;
                timer1 = 1;
                float minutes = seconds_to_count_down / 60;
                int seconds = seconds_to_count_down - (60 * (int)minutes); 
                setcountdowntext((int)minutes,seconds);
            }else
            {
                timer1 = timer1 - Time.deltaTime;
            }
        }
    }

    private void setcountdowntext(int minutes,int seconds)
    {
        countdown_txt.text = $"{minutes}:{seconds:00}";
    }
}
