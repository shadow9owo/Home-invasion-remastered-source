using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using XInputDotNetPure;

public class ingameui : MonoBehaviour
{
	public Button tryagain;

	public Button backtomenu;

	public GameObject cursor;

	public Button[] buttonstointeractwith;

	private int btnstate = 0;
	private int dpadstate = 0;

	private Color defcolor, hovercolor;

	private int currentbtnsel = 0;

	public AudioSource heartbeat;

	private void Start()
	{
		defcolor = new Color(1, 1,1, 64f / 255f);
		hovercolor = new Color(1, 1,1, 1);
		if (cursor.activeSelf)
        {
			cursor.SetActive(false);
		}
		heartbeat.Stop();
		tryagain.onClick.AddListener(tryagainclicked);
		backtomenu.onClick.AddListener(backtomenuclicked);
	}

    private void Update()
    {
		if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected || true)
		{
			if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Pressed && dpadstate == 0)
            {
				buttonstointeractwith[currentbtnsel].GetComponentInChildren<Text>().color = defcolor;
				currentbtnsel = Mathf.Clamp(currentbtnsel + 1, 0, buttonstointeractwith.Length);
				buttonstointeractwith[currentbtnsel].GetComponentInChildren<Text>().color = hovercolor;
				
				dpadstate = 1;
            }
			if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Pressed && dpadstate == 0)
			{
				currentbtnsel = Mathf.Clamp(currentbtnsel - 1, 0, buttonstointeractwith.Length);
				dpadstate = 1;
			}
			if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Released && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Released)
            {
				dpadstate = 0;
            }
			if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && btnstate == 0)
            {
				btnstate = 1;
				buttonstointeractwith[currentbtnsel].onClick.Invoke();
            }
			if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Released)
            {
				btnstate = 0;
            }
			if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
			{
				Cursor.visible = false;
				Cursor.lockState = CursorLockMode.Locked;
				buttonstointeractwith[currentbtnsel].GetComponentInChildren<Text>().color = hovercolor;
			}else
            {
				Cursor.visible = true;
				Cursor.lockState = CursorLockMode.None;
			}
		}
    }

    private void tryagainclicked()
	{
		Time.timeScale = 1f;
		globalvars.resetvars();
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}

	private void backtomenuclicked()
	{
		Time.timeScale = 1f;
		globalvars.resetvars();
		SceneManager.LoadScene(1);
	}
}
