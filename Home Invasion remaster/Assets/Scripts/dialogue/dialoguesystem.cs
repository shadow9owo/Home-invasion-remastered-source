using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class dialoguesystem : MonoBehaviour
{
    public static IEnumerator dialogue(string[] dialoguetxtarr, float characterdelay, Text dialogueuitxt, GameObject[] faces, GameObject dialogueui)
    {
        foreach (var item in dialoguetxtarr)
        {
            Debug.Log(item);
        }
        globalvars.canmove = false;
        globalvars.cantpause = true;
        globalvars.canshoot = false;
        dialogueui.SetActive(true);

        foreach (string dialoguetxt in dialoguetxtarr)
        {
            foreach (char character in dialoguetxt)
            {
                faces[0].SetActive(false);
                faces[1].SetActive(true);
                dialogueuitxt.text = dialogueuitxt.text + character;
                yield return new WaitForSeconds(characterdelay / 2);
                faces[1].SetActive(false);
                faces[0].SetActive(true);
                yield return new WaitForSeconds(characterdelay / 2);
                if (Input.anyKey)
                {
                    dialogueuitxt.text = dialoguetxt;
                    break;
                }
            }

            faces[1].SetActive(false);
            faces[0].SetActive(true);

            yield return new WaitForSeconds(0.5f);

            dialogueuitxt.text = "";
        }

        dialogueuitxt.text = "";
        globalvars.canshoot = true;
        globalvars.canmove = true;
        globalvars.cantpause = false;
        dialogueui.SetActive(false);
    }
}
