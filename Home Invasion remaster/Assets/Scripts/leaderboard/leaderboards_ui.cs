using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using PlayFab.ClientModels;
using PlayFab;

public class leaderboards_ui : MonoBehaviour
{
    public InputField name;
    public Button login,openleaderboard;

    public Text err;

    public GameObject leaderboards;
    // Start is called before the first frame update
    void Start()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            openleaderboard.gameObject.SetActive(false);
            login.gameObject.SetActive(false);
            name.gameObject.SetActive(false);
            err.gameObject.SetActive(true);
        }else
        {
            login.onClick.AddListener(() => events(0));
            openleaderboard.onClick.AddListener(() => events(1));
        }
    }

    private void OnEnable()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                openleaderboard.gameObject.SetActive(false);
                login.gameObject.SetActive(false);
                name.gameObject.SetActive(false);
                err.gameObject.SetActive(true);
                return;
            }
        }
        if (!string.IsNullOrEmpty(globalvars.username))
        {
            openleaderboard.gameObject.SetActive(true);
            login.gameObject.SetActive(false);
            name.gameObject.SetActive(false);
        }
    }

    void events(int type)
    {
        switch (type)
        {
            case 0:
                if (string.IsNullOrEmpty(name.text) || string.IsNullOrWhiteSpace(name.text) || name.text.Length > 16 || name.text.Length < 3 || name.text.ToLower().Contains("admin")) return; 
                var request = new UpdateUserTitleDisplayNameRequest
                {
                    DisplayName = name.text
                };
                PlayFabClientAPI.UpdateUserTitleDisplayName(request,ondisplaynameupdate,onerror);
                break;
            case 1:
                leaderboards.SetActive(true);
                globalvars.mp_ui_disabled = true;
                break;
            default:
                break;
        }
    }

    void ondisplaynameupdate(UpdateUserTitleDisplayNameResult result)
    {
        globalvars.username = name.text;
        openleaderboard.gameObject.SetActive(true);
        login.gameObject.SetActive(false);
        name.gameObject.SetActive(false);
    }

    void onerror(PlayFabError err)
    {
        Debug.Log(err.GenerateErrorReport());
    }
}
