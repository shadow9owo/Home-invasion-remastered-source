using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure;

public class controllerutils : MonoBehaviour
{
    public static bool controlleranykeypressed()
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed ||
            GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Pressed ||
            GamePad.GetState(PlayerIndex.One).Buttons.X == ButtonState.Pressed ||
            GamePad.GetState(PlayerIndex.One).Buttons.Y == ButtonState.Pressed ||
            GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed ||
            GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            GamePad.GetState(PlayerIndex.One).Buttons.LeftShoulder == ButtonState.Pressed ||
            GamePad.GetState(PlayerIndex.One).Buttons.RightShoulder == ButtonState.Pressed ||
            GamePad.GetState(PlayerIndex.One).Buttons.LeftStick == ButtonState.Pressed ||
            GamePad.GetState(PlayerIndex.One).Buttons.RightStick == ButtonState.Pressed)
        {
            return true;
        }else { return false; }
    }

    public static bool dpadisreleased()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Released &&
            XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Released &&
            XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Left == ButtonState.Released &&
            XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Right == ButtonState.Released)
        {
            return true;
        }else { return false; }
    }

    public static bool dpadispressed()
    {
        if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Down == ButtonState.Pressed &&
            XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Up == ButtonState.Pressed &&
            XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Left == ButtonState.Pressed &&
            XInputDotNetPure.GamePad.GetState(PlayerIndex.One).DPad.Right == ButtonState.Pressed)
        {
            return true;
        }
        else { return false; }
    }
}
