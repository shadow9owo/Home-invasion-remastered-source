using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class mp_ui_tabs : MonoBehaviour
{
    public Button bot, stats , lan;
    public GameObject bot_ui, stats_ui , lan_ui;

    private void Start()
    {
        try
        {
            bot.onClick.AddListener(() => clickevents(1));
        }
        catch (System.Exception)
        {

        }
        try
        {
            lan.onClick.AddListener(() => clickevents(2));
        }
        catch (System.Exception)
        {

        }
        try
        {
            stats.onClick.AddListener(() => clickevents(3));
        }
        catch (System.Exception)
        {

        }
    }

    private void clickevents(int e)
    {
        switch (e)
        {
            case 1:
                bot_ui.SetActive(true);
                stats_ui.SetActive(false);
                lan_ui.SetActive(false);
                lan.GetComponentInChildren<Text>().color = new Color(lan.GetComponentInChildren<Text>().color.r, lan.GetComponentInChildren<Text>().color.g, lan.GetComponentInChildren<Text>().color.b, .5f);
                stats.GetComponentInChildren<Text>().color = new Color(stats.GetComponentInChildren<Text>().color.r, stats.GetComponentInChildren<Text>().color.g, stats.GetComponentInChildren<Text>().color.b, 0.5f);
                bot.GetComponentInChildren<Text>().color = new Color(bot.GetComponentInChildren<Text>().color.r, bot.GetComponentInChildren<Text>().color.g, bot.GetComponentInChildren<Text>().color.b, 1f);
                break;
            case 2:
                bot_ui.SetActive(false);
                stats_ui.SetActive(false);
                lan_ui.SetActive(true);
                lan.GetComponentInChildren<Text>().color = new Color(lan.GetComponentInChildren<Text>().color.r, lan.GetComponentInChildren<Text>().color.g, lan.GetComponentInChildren<Text>().color.b, 1f);
                stats.GetComponentInChildren<Text>().color = new Color(stats.GetComponentInChildren<Text>().color.r, stats.GetComponentInChildren<Text>().color.g, stats.GetComponentInChildren<Text>().color.b, 0.5f);
                bot.GetComponentInChildren<Text>().color = new Color(bot.GetComponentInChildren<Text>().color.r, bot.GetComponentInChildren<Text>().color.g, bot.GetComponentInChildren<Text>().color.b, 0.5f);
                break;
            case 3:
                bot_ui.SetActive(false);
                stats_ui.SetActive(true);
                lan_ui.SetActive(false);
                lan.GetComponentInChildren<Text>().color = new Color(lan.GetComponentInChildren<Text>().color.r, lan.GetComponentInChildren<Text>().color.g, lan.GetComponentInChildren<Text>().color.b, 0.5f);
                stats.GetComponentInChildren<Text>().color = new Color(stats.GetComponentInChildren<Text>().color.r, stats.GetComponentInChildren<Text>().color.g, stats.GetComponentInChildren<Text>().color.b, 1f);
                bot.GetComponentInChildren<Text>().color = new Color(bot.GetComponentInChildren<Text>().color.r, bot.GetComponentInChildren<Text>().color.g, bot.GetComponentInChildren<Text>().color.b, 0.5f);
                break;
            default:
                break;
        }
    }
}
