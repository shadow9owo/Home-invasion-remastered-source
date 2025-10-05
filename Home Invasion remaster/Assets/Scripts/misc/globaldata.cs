using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class globaldata : MonoBehaviour
{
    public static string[] editortutorial = {
        "theres aprx 28 textures as of the 1.0.0.0",
        "\n- 16 of those are tile textures",
        "and 12 of those are sprite textures",
        "now the most important textures are (as of 0.0.6.2 alpha)",
        "\ntexture 10 (the enemy texture) placing this one down will basically spawn an enemy in the level",
        "thoe the path finding is not great so yea",
        "\nand texture 4 touching this texture (you have to also have add hitboxes toggled on for this to work)\nwill send you back to the main menu ending the level",
        "also the camera is on -100z so anything that is on a layer that is smaller than -100 will not be visible\n(because it will be behind the camera)\nand thats about it the maps are stored in\n",
        "on windows - C:\\Users\\%username%\\AppData\\LocalLow\\shadowstudios\\Home Invasion Remastered",
        "on linux - $XDG_CONFIG_HOME/unity3d/shadowstudios or $HOME/.config/unity3d/shadowstudios \n(the linux paths are untested)",
        "or just click the \"open the map directory\" button",
        "\nalso dont share the json files in the editor (sub folder of the maps folder) folder as those are ",
        "unencrypted and if you want to share something with someone and you dont want that to be ",
        "tampered with then share the json file thats in the maps folder",
        "\nand also you can move textures and grid textures using wasd\nand rotate textures (not grid textures using \"Q\" and \"E\"",
        "\n so yea thats about it (also this guide may be outdated) but it still serves its purpuse",
        "\n\nnote : the files in the editor folder are not encrypted so yea just wanted to mention it i know that they were encrypted in older versions",
        "\nbut i have removed the encryption as it was causing more issues than it solved"
    };

    public static string[] note =
    {
        "no theres not a way to change your username\n\nblame microsoft"
    };
}
