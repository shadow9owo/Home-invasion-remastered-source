using UnityEngine;
using XInputDotNetPure;

public class menucontrollerexitbtnfixes : MonoBehaviour
{
    public GameObject[] exitbtns;
    private bool connected = false;

    private void FixedUpdate()
    {
        if (connected == XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected) return;
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
            connected = true;
            foreach (var item in exitbtns)
            {
                item.SetActive(!connected);
            }
        }else
        {
            connected = false;
            foreach (var item in exitbtns)
            {
                item.SetActive(!connected);
            }
        }
    }
}
