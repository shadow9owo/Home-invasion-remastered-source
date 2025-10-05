using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class spawngameobject : MonoBehaviour
{
    public GameObject rawsprite;

    public TileBase[] tiles;
    public Tilemap tilemap;
    public Grid grid;

    private float timer = 0f;

    private GameObject lastobjectplaced;

    public InputField zpos, xscale, yscale, zrot,textureid,tiletextureid,hexcolor,transparency;

    public Toggle addhitbox,enablegrid;

    public Texture2D[] texture;

    public RawImage tilepreview, texturepreview;

    public static int currentaction = 1;

    private Vector3Int lasttiletag;

    public static Dictionary<Vector3Int, string> tileTags = new Dictionary<Vector3Int, string>();
    public static Dictionary<Vector3Int, string> tilehitbox = new Dictionary<Vector3Int, string>();
    public static Dictionary<Vector3Int, int> tiletextureid1 = new Dictionary<Vector3Int, int>();
    public static Dictionary<Vector3, int> textureid2 = new Dictionary<Vector3, int>();

    public static int textureselected = 0;

    public Texture2D inttotexture2d(int selectedtexture)
    {
        return texture[selectedtexture];
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0) && enablegrid.isOn)
        {
            if (IsPointerOverUIElement())
            {
                lastobjectplaced = null;
                return;
            }

            switch (currentaction)
            {
                case 1:
                    if (enablegrid.isOn)
                    {
                        lastobjectplaced = null;
                        Vector3 worldPosition1 = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                        Vector3Int cellPosition1 = grid.WorldToCell(worldPosition1);
                        ClearDataForGridPosition(cellPosition1);

                        int.TryParse(tiletextureid.text, out int parsed);
                        Debug.Log(System.Math.Clamp(parsed, 0,16));
                        tiletextureid1[cellPosition1] = System.Math.Clamp(parsed, 0, 16);

                        tilemap.SetTile(cellPosition1, tiles[System.Math.Clamp(parsed, 0, 16)]);

                        if (tileTags.ContainsKey(cellPosition1))
                        {
                            tileTags[cellPosition1] = tag;
                            lasttiletag = cellPosition1;
                            if (addhitbox.isOn)
                            {
                                tilehitbox[cellPosition1] = tag;
                            }
                        }
                        else
                        {
                            tileTags.Add(cellPosition1, tag);
                            if (addhitbox.isOn)
                            {
                                tilehitbox.Add(cellPosition1, tag);
                            }
                        }
                    }
                    else
                    {
                        lasttiletag = Vector3Int.zero;

                        Vector3 mousePos = Input.mousePosition;
                        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

                        var x = Instantiate(rawsprite);

                        lastobjectplaced = x;

                        float.TryParse(zpos.text, out float zposi);

                        int.TryParse(textureid.text, out int parsed);

                        textureselected = System.Math.Clamp(parsed, 0, 12); //stays at 0 def value

                        if (zpos.text != null)
                        {
                            x.transform.position = new Vector3(worldPos.x, worldPos.y, zposi);
                        }
                        else
                        {
                            x.transform.position = worldPos;
                        }

                        float xscalef, yscalef;
                        float.TryParse(yscale.text, out yscalef);
                        float.TryParse(xscale.text, out xscalef);
                         
                        if (xscalef <= 0)
                        {
                            xscalef = 1;
                        }
                        if (yscalef <= 0)
                        {
                            yscalef = 1;
                        }

                        if (yscale.text != null)
                        {
                            if (textureselected == 10)
                            {
                                yscalef = yscalef * 26.62083f;
                            }
                        }
                        else
                        {
                            if (textureselected == 10)
                            {
                                yscalef = 1 * 26.62083f;
                            }
                            else
                            {
                                yscalef = 1;
                            }
                        }

                        if (xscale.text != null)
                        {
                            if (textureselected == 10)
                            {
                                xscalef = 1 * 35.70094f;
                            }
                        }
                        else
                        {
                            if (textureselected == 10)
                            {
                                xscalef = 1 * 35.70094f;
                            }
                            else
                            {
                                xscalef = 1;
                            }
                        }

                        x.transform.localScale = new Vector3(xscalef, yscalef, 1);

                        float.TryParse(zrot.text, out float zrotf);

                        zrotf = Mathf.Clamp(zrotf, -10, 10);

                        if (zrot.text != null)
                        {
                            x.transform.eulerAngles = new Vector3
                            (
                                x.transform.eulerAngles.x,
                                x.transform.eulerAngles.y,
                                zrotf
                            );
                        }

                        textureid2[x.transform.position] = textureselected;

                        Debug.Log(textureselected);

                        x.tag = "savable";

                        x.SetActive(true);

                        if (addhitbox.isOn)
                        {
                            GameObject y = new GameObject("hitbox");
                            y.SetActive(false);
                            y.transform.parent = x.transform;
                            y.tag = "savable";
                        }

                        x.GetComponent<SpriteRenderer>().sprite = Sprite.Create(inttotexture2d(textureselected), new Rect(0, 0, inttotexture2d(textureselected).width, inttotexture2d(textureselected).height), Vector2.one * 0.5f);
                        if (!string.IsNullOrEmpty(hexcolor.text.Trim()) && hexcolor.text.Trim().Length == 6 && System.Text.RegularExpressions.Regex.IsMatch(hexcolor.text.Trim(), @"^[0-9A-Fa-f]{6}$"))
                        {
                            try
                            {
                                var rgb = utils.HexToRGBVector3(hexcolor.text.Trim());
                                x.GetComponent<SpriteRenderer>().color = new Color(rgb.r, rgb.g, rgb.b);
                            }
                            catch
                            {
                                x.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1);
                            }
                        }
                        else
                        {
                            x.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1);
                        }

                        if (!string.IsNullOrEmpty(transparency.text))
                        {
                            float.TryParse(transparency.text, out float res);
                            res = res / 255f;
                            x.GetComponent<SpriteRenderer>().color = new Color(x.GetComponent<SpriteRenderer>().color.r, x.GetComponent<SpriteRenderer>().color.g, x.GetComponent<SpriteRenderer>().color.b, res);
                        }
                    }
                    break;
                case 2:
                    Debug.Log("1");

                    Vector3 worldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    Vector3Int cellPosition = grid.WorldToCell(worldPosition);

                    if (tileTags.TryGetValue(cellPosition, out string currentTag) && currentTag == tag)
                    {
                        tilemap.SetTile(cellPosition, null);
                        tileTags.Remove(cellPosition);
                        if (addhitbox.isOn)
                        {
                            tilehitbox.Remove(cellPosition);
                        }
                    }
                    Vector3 mousePos1 = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    Vector2 mousePos2D = new Vector2(mousePos1.x, mousePos1.y);

                    RaycastHit2D hit = Physics2D.Raycast(mousePos2D, Vector2.zero);

                    if (hit.collider != null)
                    {
                        Debug.Log("2");

                        if (hit.collider.CompareTag("savable"))
                        {
                            Debug.Log("3");
                            Destroy(hit.collider.gameObject);
                        }
                    }

                    break;
                default:
                    break;
            }
        }
        if (lastobjectplaced != null)
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                lastobjectplaced.transform.position = new Vector3(lastobjectplaced.transform.position.x, lastobjectplaced.transform.position.y + 0.5f, lastobjectplaced.transform.position.z);
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                lastobjectplaced.transform.position = new Vector3(lastobjectplaced.transform.position.x, lastobjectplaced.transform.position.y - 0.5f, lastobjectplaced.transform.position.z);
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                lastobjectplaced.transform.position = new Vector3(lastobjectplaced.transform.position.x + 0.5f, lastobjectplaced.transform.position.y, lastobjectplaced.transform.position.z);
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                lastobjectplaced.transform.position = new Vector3(lastobjectplaced.transform.position.x - 0.5f, lastobjectplaced.transform.position.y, lastobjectplaced.transform.position.z);
            }

            if (Input.GetKey(KeyCode.Q) && timer <= 0)
            {
                lastobjectplaced.transform.eulerAngles = new Vector3
                (
                    lastobjectplaced.transform.eulerAngles.x,
                    lastobjectplaced.transform.eulerAngles.y,
                    Mathf.Clamp(lastobjectplaced.transform.eulerAngles.z + 5, -360, 360)
                ); 
                timer = 0.15f;
            }else if (Input.GetKey(KeyCode.Q) && timer > 0)
            {
                timer = timer - Time.deltaTime;
            }

            if (Input.GetKey(KeyCode.E) && timer <= 0)
            {
                lastobjectplaced.transform.eulerAngles = new Vector3
                (
                    lastobjectplaced.transform.eulerAngles.x,
                    lastobjectplaced.transform.eulerAngles.y,
                    Mathf.Clamp(lastobjectplaced.transform.eulerAngles.z - 5, -360, 360)
                );
                timer = 0.15f;
            }else if (Input.GetKey(KeyCode.E) && timer > 0)
            {
                timer = timer - Time.deltaTime;
            }

            if (Input.GetKeyUp(KeyCode.Q) && Input.GetKeyUp(KeyCode.E))
            {
                timer = 0f;
            }
        }
        else
        {
            if (lasttiletag != Vector3Int.zero)
            {
                int parsedTextureId;
                int.TryParse(tiletextureid.text, out parsedTextureId);
                Vector3Int newVec = Vector3Int.zero;

                if (Input.GetKeyDown(KeyCode.W))
                {
                    newVec = new Vector3Int(lasttiletag.x, lasttiletag.y + 1, lasttiletag.z);
                }
                else if (Input.GetKeyDown(KeyCode.S))
                {
                    newVec = new Vector3Int(lasttiletag.x, lasttiletag.y - 1, lasttiletag.z);
                }
                else if (Input.GetKeyDown(KeyCode.D))
                {
                    newVec = new Vector3Int(lasttiletag.x + 1, lasttiletag.y, lasttiletag.z);
                }
                else if (Input.GetKeyDown(KeyCode.A))
                {
                    newVec = new Vector3Int(lasttiletag.x - 1, lasttiletag.y, lasttiletag.z);
                }

                if (newVec != Vector3Int.zero)
                {
                    tiletextureid1.Remove(lasttiletag);

                    tiletextureid1.Add(newVec, parsedTextureId);

                    if (tilehitbox.ContainsKey(lasttiletag))
                    {
                        tilehitbox.Remove(lasttiletag);
                        tilehitbox.Add(newVec, tag);
                    }


                    tilemap.SetTile(lasttiletag, null);
                    tilemap.SetTile(newVec, tiles[Mathf.Clamp(parsedTextureId, 0, 17)]);

                    lasttiletag = newVec;
                }
            }
        }
    }

    private void ClearDataForGridPosition(Vector3Int cellPosition)
    {
        if (tiletextureid1.ContainsKey(cellPosition))
        {
            tiletextureid1.Remove(cellPosition);
        }

        if (tileTags.ContainsKey(cellPosition))
        {
            tileTags.Remove(cellPosition);
            if (tilehitbox.ContainsKey(cellPosition))
            {
                tilehitbox.Remove(cellPosition);
            }
        }

        tilemap.SetTile(cellPosition, null);
    }

    public bool IsPointerOverUIElement()
    {
        return IsPointerOverUIElement(GetEventSystemRaycastResults());
    }

    private bool IsPointerOverUIElement(List<RaycastResult> eventSystemRaysastResults)
    {
        for (int index = 0; index < eventSystemRaysastResults.Count; index++)
        {
            RaycastResult curRaysastResult = eventSystemRaysastResults[index];
            if (curRaysastResult.gameObject.layer == 5)
                return true;
        }
        return false;
    }

    static List<RaycastResult> GetEventSystemRaycastResults()
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = Input.mousePosition;
        List<RaycastResult> raysastResults = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, raysastResults);
        return raysastResults;
    }
}
