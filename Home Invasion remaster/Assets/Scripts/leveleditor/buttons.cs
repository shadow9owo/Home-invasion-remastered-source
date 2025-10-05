using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json;
using System.Text;
using System.IO;
using UnityEngine.SceneManagement;

public class buttons : MonoBehaviour
{
    public Button save,delaction,placeaction,exit,export,qplay;

    public Text currentaction,message;

    private GameObject[] objectswithtag;

    int texture2dtoint(SpriteRenderer selectedtexture)
    {
        Debug.Log(selectedtexture.sprite.name);
        switch (selectedtexture.sprite.name)
        {
            case "placeholder_texture":
                return 0;
            case "doors":
                return 1;
            case "crate":
                return 2;
            case "fridge":
                return 3;
            case "vendingmachine":
                return 4;
            case "whitecrackedwall":
                return 5;
            case "suicide":
                return 6;
            case "brokenvendingmachine":
                return 7;
            case "barrel":
                return 8;
            case "chains":
                return 9;
            default:
                return 0;
        }
    }

    private void Start()
    {
        save.onClick.AddListener(() => saveclicked());
        delaction.onClick.AddListener(() => clickactionsel(2));
        placeaction.onClick.AddListener(() => clickactionsel(1));
        exit.onClick.AddListener(() => clickactionsel(3));
        qplay.onClick.AddListener(() => clickactionsel(4));
        export.onClick.AddListener(() => exportclicked());
    }

    private void clickactionsel(int type)
    {
        switch (type)
        {
            case 1:
                spawngameobject.currentaction = type;
                currentaction.text = "currently selected action : place";
                break;
            case 2:
                spawngameobject.currentaction = type;
                currentaction.text = "currently selected action : delete";
                break;
            case 3:
                SceneManager.LoadScene(1);
                break;
            case 4:
                string tmp;
                tmp = globalvars.createdmapname;
                globalvars.resetvars();
                globalvars.createdmapname = tmp;
                saveclicked();
                exportclicked();
                SceneManager.LoadScene(11);
                break;
            default:
                break;
        }
    }

    bool hasahitbox(GameObject gameobject)
    {
        foreach (var item in gameobject.GetComponentsInChildren<Transform>(true))
        {
            if (item.name == "hitbox")
            {
                return true;
            }
        }
        return false;
    }

    private void exportclicked()
    {
        objectswithtag = GameObject.FindGameObjectsWithTag("savable");

        StringBuilder sb = new StringBuilder();
        StringWriter sw = new StringWriter(sb);

        using (JsonWriter writer = new JsonTextWriter(sw))
        {
            writer.WriteStartArray();
            if (objectswithtag.Length < 1)
            {
                foreach (var item in objectswithtag)
                {
                    writer.Formatting = Formatting.None;

                    writer.WriteStartObject();

                    writer.WritePropertyName("posx");
                    writer.WriteValue(item.transform.position.x);
                    writer.WritePropertyName("posy");
                    writer.WriteValue(item.transform.position.y);
                    writer.WritePropertyName("posz");
                    writer.WriteValue(item.transform.position.z);
                    writer.WritePropertyName("rotx");
                    writer.WriteValue(item.transform.rotation.x);
                    writer.WritePropertyName("roty");
                    writer.WriteValue(item.transform.rotation.y);
                    writer.WritePropertyName("rotz");
                    writer.WriteValue(item.transform.rotation.z);
                    writer.WritePropertyName("rotw");
                    writer.WriteValue(item.transform.rotation.w);
                    writer.WritePropertyName("scalex");
                    writer.WriteValue(item.transform.localScale.x);
                    writer.WritePropertyName("scaley");
                    writer.WriteValue(item.transform.localScale.y);
                    writer.WritePropertyName("scalez");
                    writer.WriteValue(item.transform.localScale.z);
                    writer.WritePropertyName("colorr");
                    writer.WriteValue(item.gameObject.GetComponent<SpriteRenderer>().color.r);
                    writer.WritePropertyName("colorg");
                    writer.WriteValue(item.gameObject.GetComponent<SpriteRenderer>().color.g);
                    writer.WritePropertyName("colorb");
                    writer.WriteValue(item.gameObject.GetComponent<SpriteRenderer>().color.b);
                    writer.WritePropertyName("colora");
                    writer.WriteValue(item.gameObject.GetComponent<SpriteRenderer>().color.a);
                    writer.WritePropertyName("hitbox");
                    writer.WriteValue(hasahitbox(item));
                    writer.WritePropertyName("textureid");
                    spawngameobject.textureid2.TryGetValue(item.transform.position, out int test);
                    writer.WriteValue(test);
                    writer.WritePropertyName("type");
                    writer.WriteValue(0);

                    writer.WriteEndObject();
                }
                foreach (var item1 in spawngameobject.tileTags)
                {
                    writer.Formatting = Formatting.None;

                    writer.WriteStartObject();

                    writer.WritePropertyName("posx");
                    writer.WriteValue(item1.Key.x);
                    writer.WritePropertyName("posy");
                    writer.WriteValue(item1.Key.y);
                    writer.WritePropertyName("posz");
                    writer.WriteValue(item1.Key.z);
                    writer.WritePropertyName("rotx");
                    writer.WriteValue(0);
                    writer.WritePropertyName("roty");
                    writer.WriteValue(0);
                    writer.WritePropertyName("rotz");
                    writer.WriteValue(0);
                    writer.WritePropertyName("rotw");
                    writer.WriteValue(0);
                    writer.WritePropertyName("scalex");
                    writer.WriteValue(0);
                    writer.WritePropertyName("scaley");
                    writer.WriteValue(0);
                    writer.WritePropertyName("scalez");
                    writer.WriteValue(0);
                    writer.WritePropertyName("hitbox");
                    writer.WriteValue(spawngameobject.tilehitbox.ContainsKey(item1.Key));
                    writer.WritePropertyName("textureid");
                    spawngameobject.tiletextureid1.TryGetValue(item1.Key, out int test);
                    writer.WriteValue(test);
                    writer.WritePropertyName("type");
                    writer.WriteValue(1);

                    writer.WriteEndObject();
                }
            }
            else
            {
                foreach (var item in objectswithtag)
                {
                    writer.Formatting = Formatting.None;

                    writer.WriteStartObject();

                    writer.WritePropertyName("posx");
                    writer.WriteValue(item.transform.position.x);
                    writer.WritePropertyName("posy");
                    writer.WriteValue(item.transform.position.y);
                    writer.WritePropertyName("posz");
                    writer.WriteValue(item.transform.position.z);
                    writer.WritePropertyName("rotx");
                    writer.WriteValue(item.transform.rotation.x);
                    writer.WritePropertyName("roty");
                    writer.WriteValue(item.transform.rotation.y);
                    writer.WritePropertyName("rotz");
                    writer.WriteValue(item.transform.rotation.z);
                    writer.WritePropertyName("rotw");
                    writer.WriteValue(item.transform.rotation.w);
                    writer.WritePropertyName("scalex");
                    writer.WriteValue(item.transform.localScale.x);
                    writer.WritePropertyName("scaley");
                    writer.WriteValue(item.transform.localScale.y);
                    writer.WritePropertyName("scalez");
                    writer.WriteValue(item.transform.localScale.z);
                    writer.WritePropertyName("colorr");
                    writer.WriteValue(item.gameObject.GetComponent<SpriteRenderer>().color.r);
                    writer.WritePropertyName("colorg");
                    writer.WriteValue(item.gameObject.GetComponent<SpriteRenderer>().color.g);
                    writer.WritePropertyName("colorb");
                    writer.WriteValue(item.gameObject.GetComponent<SpriteRenderer>().color.b);
                    writer.WritePropertyName("colora");
                    writer.WriteValue(item.gameObject.GetComponent<SpriteRenderer>().color.a);
                    writer.WritePropertyName("hitbox");
                    writer.WriteValue(hasahitbox(item));
                    writer.WritePropertyName("textureid");
                    spawngameobject.textureid2.TryGetValue(item.transform.position, out int test);
                    writer.WriteValue(test);
                    writer.WritePropertyName("type");
                    writer.WriteValue(0);

                    writer.WriteEndObject();
                }
                foreach (var item1 in spawngameobject.tileTags)
                {
                    foreach (var item in objectswithtag)
                    {
                        writer.Formatting = Formatting.None;

                        writer.WriteStartObject();

                        writer.WritePropertyName("posx");
                        writer.WriteValue(item1.Key.x);
                        writer.WritePropertyName("posy");
                        writer.WriteValue(item1.Key.y);
                        writer.WritePropertyName("posz");
                        writer.WriteValue(item1.Key.z);
                        writer.WritePropertyName("rotx");
                        writer.WriteValue(item.transform.rotation.x);
                        writer.WritePropertyName("roty");
                        writer.WriteValue(item.transform.rotation.y);
                        writer.WritePropertyName("rotz");
                        writer.WriteValue(item.transform.rotation.z);
                        writer.WritePropertyName("rotw");
                        writer.WriteValue(item.transform.rotation.w);
                        writer.WritePropertyName("scalex");
                        writer.WriteValue(item.transform.localScale.x);
                        writer.WritePropertyName("scaley");
                        writer.WriteValue(item.transform.localScale.y);
                        writer.WritePropertyName("scalez");
                        writer.WriteValue(item.transform.localScale.z);
                        writer.WritePropertyName("hitbox");
                        writer.WriteValue(spawngameobject.tilehitbox.ContainsKey(item1.Key));
                        writer.WritePropertyName("textureid");
                        spawngameobject.tiletextureid1.TryGetValue(item1.Key, out int test);
                        writer.WriteValue(test);
                        writer.WritePropertyName("type");
                        writer.WriteValue(1);

                        writer.WriteEndObject();
                    }
                }
            }
            writer.WriteEndArray();
        }

        if (!File.Exists(globalvars.customlevelpath + globalvars.createdmapname + ".json"))
        {
            FileStream file = File.Create(globalvars.customlevelpath + globalvars.createdmapname + ".json");
            file.Close();
        }
        else
        {
            File.Delete(globalvars.customlevelpath + globalvars.createdmapname + ".json");
        }
        File.WriteAllText(globalvars.customlevelpath + globalvars.createdmapname + ".json", sw.ToString());
        
        string arr = File.ReadAllText(globalvars.customlevelpath + globalvars.createdmapname + ".json");
        File.WriteAllText(globalvars.customlevelpath + globalvars.createdmapname + ".json", arr);

        StartCoroutine(utils.send_notification("your map has been exported", message));

        return;
    }

    private void saveclicked()
    {
        objectswithtag = GameObject.FindGameObjectsWithTag("savable");

        StringBuilder sb = new StringBuilder();
        StringWriter sw = new StringWriter(sb);

        using (JsonWriter writer = new JsonTextWriter(sw))
        {

            writer.WriteStartArray();

            writer.Formatting = Formatting.None;

            foreach (var item in objectswithtag)
            {
                try
                {
                    writer.WriteStartObject();

                    writer.WritePropertyName("posx");
                    writer.WriteValue(item.transform.position.x);
                    writer.WritePropertyName("posy");
                    writer.WriteValue(item.transform.position.y);
                    writer.WritePropertyName("posz");
                    writer.WriteValue(item.transform.position.z);
                    writer.WritePropertyName("rotx");
                    writer.WriteValue(item.transform.rotation.x);
                    writer.WritePropertyName("roty");
                    writer.WriteValue(item.transform.rotation.y);
                    writer.WritePropertyName("rotz");
                    writer.WriteValue(item.transform.rotation.z);
                    writer.WritePropertyName("rotw");
                    writer.WriteValue(item.transform.rotation.w);
                    writer.WritePropertyName("scalex");
                    writer.WriteValue(item.transform.localScale.x);
                    writer.WritePropertyName("scaley");
                    writer.WriteValue(item.transform.localScale.y);
                    writer.WritePropertyName("scalez");
                    writer.WriteValue(item.transform.localScale.z);
                    writer.WritePropertyName("colorr");
                    writer.WriteValue(item.gameObject.GetComponent<SpriteRenderer>().color.r);
                    writer.WritePropertyName("colorg");
                    writer.WriteValue(item.gameObject.GetComponent<SpriteRenderer>().color.g);
                    writer.WritePropertyName("colorb");
                    writer.WriteValue(item.gameObject.GetComponent<SpriteRenderer>().color.b);
                    writer.WritePropertyName("colora");
                    writer.WriteValue(item.gameObject.GetComponent<SpriteRenderer>().color.a);
                    writer.WritePropertyName("hitbox");
                    writer.WriteValue(hasahitbox(item));
                    writer.WritePropertyName("textureid");
                    spawngameobject.textureid2.TryGetValue(item.transform.position, out int test);
                    writer.WriteValue(test);
                    writer.WritePropertyName("type");
                    writer.WriteValue(0);

                    writer.WriteEndObject();
                }
                catch (System.Exception)
                {
                    // Handle exception or log error if necessary
                }
            }

            foreach (var item1 in spawngameobject.tileTags)
            {
                writer.WriteStartObject();

                writer.WritePropertyName("posx");
                writer.WriteValue(item1.Key.x);
                writer.WritePropertyName("posy");
                writer.WriteValue(item1.Key.y);
                writer.WritePropertyName("posz");
                writer.WriteValue(item1.Key.z);
                writer.WritePropertyName("rotx");
                writer.WriteValue(item1.Key.x);
                writer.WritePropertyName("roty");
                writer.WriteValue(item1.Key.y);
                writer.WritePropertyName("rotz");
                writer.WriteValue(item1.Key.z);
                writer.WritePropertyName("scalex");
                writer.WriteValue(item1.Key.x);
                writer.WritePropertyName("scaley");
                writer.WriteValue(item1.Key.y);
                writer.WritePropertyName("scalez");
                writer.WriteValue(item1.Key.z);
                writer.WritePropertyName("hitbox");
                writer.WriteValue(spawngameobject.tilehitbox.ContainsKey(item1.Key));
                writer.WritePropertyName("textureid");
                spawngameobject.tiletextureid1.TryGetValue(item1.Key, out int test);
                writer.WriteValue(test);
                writer.WritePropertyName("type");
                writer.WriteValue(1);

                writer.WriteEndObject();
            }
            writer.WriteEndArray();
        }

        if (!File.Exists(globalvars.editorcustomlevelpath + globalvars.createdmapname + ".json"))
        {
            FileStream file = File.Create(globalvars.editorcustomlevelpath + globalvars.createdmapname + ".json");
            file.Close();
        }
        else
        {
            File.Delete(globalvars.editorcustomlevelpath + globalvars.createdmapname + ".json");
        }
        File.WriteAllText(globalvars.editorcustomlevelpath + globalvars.createdmapname + ".json", sw.ToString());

        StartCoroutine(utils.send_notification("your map has been saved", message));

        return;
    }
}
