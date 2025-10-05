using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XInputDotNetPure;

public class onhover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
{
	public bool locked = false;

	public GameObject lockicon;

	private Text buttonText;

	public int locktype = 0;

	private Color originalColor;

	private Color hoverColor;

	private void Start()
	{
        switch (locktype)
        {
			case 0:
				if (lockicon != null && locked && PlayerPrefs.GetInt("totalwins", 0) <= 0)
				{
					lockicon.SetActive(true);
				}
				else
				{
					locked = false;
				}
				break;
			case 1:
				if (!globalvars.develop)
                {
					lockicon.SetActive(true);
				}
				else
                {
					locked = false;
				}
				break;
			default:
                break;
        }
		buttonText = this.gameObject.GetComponentInChildren<Text>();
		originalColor = buttonText.color;
		hoverColor = new Color(originalColor.r, originalColor.g, originalColor.b, 1);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected) { return; }
		if (!locked)
        {
			buttonText.color = hoverColor;
		} else 
        {
			if (PlayerPrefs.GetInt("totalwins", 0) > 0)
            {
				buttonText.color = hoverColor;
			} 
        }
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected) { return; }
		buttonText.color = originalColor;
	}
}
