using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class mp_stats : MonoBehaviour
{
    private long exp_value;

    public Text rank, experience, kd;
    public Slider experience_val;

    public Texture2D[] rank_textures;

    public static int multiplier = 2;

    public RawImage rank_img;

    private string[] rank_names =
    {
        "Unranked",
        "Copper", //bronze
        "Bronze", //silver
        "Silver", //gold
        "Gold", //iron
        "Platinum", //sapphire
        "Diamond" //diamond
    };

    private void Start()
    {
        try
        {
            string tmpstring = PlayerPrefs.GetString("mp_exp", "");
            tmpstring = Encryption.DecryptString(tmpstring, globalvars.key);
            System.Int64.TryParse(tmpstring, out exp_value);
        }
        catch (System.Exception)
        {
            exp_value = 0;
        }

        if (exp_value < 10000 * multiplier)
        {
            experience_val.maxValue = 10000 * multiplier;
            rank.text = rank_names[0];
            rank_img.texture = rank_textures[0];
            experience_val.value = exp_value;
        }
        else if (exp_value > 10000 * multiplier && exp_value < 20000 * multiplier) // 0 - 10k exp
        {
            experience_val.minValue = 10000 * multiplier;
            experience_val.maxValue = 20000 * multiplier;
            experience_val.value = exp_value;
            rank.text = rank_names[1];
            rank_img.texture = rank_textures[1];
        }
        else if (exp_value > 20000 * multiplier && exp_value < 30000 * multiplier) // 10k - 20k exp
        {
            experience_val.minValue = 20000 * multiplier;
            experience_val.maxValue = 30000 * multiplier;
            experience_val.value = exp_value;
            rank.text = rank_names[2];
            rank_img.texture = rank_textures[2];
        }
        else if (exp_value > 30000 * multiplier && exp_value < 40000 * multiplier) // 20k - 30k exp
        {
            experience_val.minValue = 30000 * multiplier;
            experience_val.maxValue = 40000 * multiplier;
            experience_val.value = exp_value;
            rank.text = rank_names[3];
            rank_img.texture = rank_textures[3];
        }
        else if (exp_value > 40000 * multiplier && exp_value < 50000 * multiplier) // 30k - 40k exp
        {
            experience_val.minValue = 40000 * multiplier;
            experience_val.maxValue = 50000 * multiplier;
            experience_val.value = exp_value;
            rank.text = rank_names[4];
            rank_img.texture = rank_textures[4];
        }
        else if (exp_value > 50000 * multiplier && exp_value < 60000 * multiplier) // 40k - 50k exp
        {
            experience_val.minValue = 50000 * multiplier;
            experience_val.maxValue = 60000 * multiplier;
            experience_val.value = exp_value;
            rank.text = rank_names[5];
            rank_img.texture = rank_textures[5];
        }
        else if (exp_value > 60000 * multiplier && exp_value < 70000 * multiplier) // 50k - 60k exp
        {
            experience_val.minValue = 60000 * multiplier;
            experience_val.maxValue = 70000 * multiplier;
            experience_val.value = exp_value;
            rank.text = rank_names[6];
            rank_img.texture = rank_textures[6];
        }
        else if (exp_value > 70000 * multiplier)
        {
            experience_val.minValue = 70000 * multiplier;
            experience_val.maxValue = 70000 * multiplier;
            experience_val.value = experience_val.maxValue;
            rank.text = rank_names[6];
            rank_img.texture = rank_textures[6];
        }

        experience.text = $"experience : {exp_value}";

        kd.text = $"K/D: {CalculateKDR().ToString()}";
    }

    public decimal CalculateKDR()
    {
        int Deaths, Kills;
        string tmpdeath, tmpkills;

        tmpdeath = PlayerPrefs.GetString("mp_totaldeaths", "0");
        try
        {
            System.Int32.TryParse(Encryption.DecryptString(tmpdeath, globalvars.key), out Deaths);
        }
        catch (System.Exception)
        {
            Deaths = 0;
        }

        tmpkills = PlayerPrefs.GetString("mp_totalkills", "0");
        try
        {
            System.Int32.TryParse(Encryption.DecryptString(tmpkills, globalvars.key), out Kills);
        }
        catch (System.Exception)
        {
            Kills = 0;
        }

        if (Deaths == 0)
        {
            if (Kills == 0)
            {
                return 0.0m;
            }
            else
            {
                return decimal.MaxValue;
            }
        }
        else
        {
            decimal kdr = (decimal)Kills / Deaths;
            return System.Math.Round(kdr, 2);
        }
    }
}
