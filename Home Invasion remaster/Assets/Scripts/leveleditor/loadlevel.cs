using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using System.IO;
using UnityEngine.Tilemaps;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class loadlevel : MonoBehaviour
{
    public int type; // 1 - load back to editor ; 0 - load level 

    public GameObject rawsprite,enemy;

	public bool loadlevelfromstring;

	public int dlcnum;

    public TileBase[] tiles;
    public Tilemap tilemap,tilemapwhitboxes;
    public Grid grid;

    public NavMeshPlus.Components.NavMeshSurface navmesh;

    public Sprite[] texture;

    public class jsonarr
    {
        public decimal posx { get; set; }
        public decimal posy { get; set; }
        public decimal posz { get; set; }
        public decimal rotx { get; set; }
        public decimal roty { get; set; }
        public decimal rotz { get; set; }
        public decimal rotw { get; set; }
        public decimal scalex { get; set; }
        public decimal scaley { get; set; }
        public decimal scalez { get; set; }
        public decimal colorr { get; set; }
        public decimal colorg { get; set; }
        public decimal colorb { get; set; }
        public decimal colora { get; set; }
        public bool hitbox { get; set; }
        public int textureid { get; set; }
        public int type { get; set; }
    }

	private void Start()
	{
		int num = this.type;
		if (num == 0)
		{
			globalvars.canmove = false;
			globalvars.canshoot = false;
			foreach (loadlevel.jsonarr jsonarr in JsonConvert.DeserializeObject<List<loadlevel.jsonarr>>(File.ReadAllText(globalvars.customlevelpath + globalvars.createdmapname + ".json")))
			{
				int num2 = jsonarr.type;
				if (num2 != 0)
				{
					if (num2 == 1)
					{
						if (jsonarr.hitbox)
						{
							Vector3Int position = this.grid.WorldToCell(new Vector3((float)jsonarr.posx, (float)jsonarr.posy, (float)jsonarr.posz));
							this.tilemapwhitboxes.SetTile(position, this.tiles[jsonarr.textureid]);
						}
						else
						{
							Vector3Int position2 = this.grid.WorldToCell(new Vector3((float)jsonarr.posx, (float)jsonarr.posy, (float)jsonarr.posz));
							this.tilemap.SetTile(position2, this.tiles[jsonarr.textureid]);
						}
					}
				}
				else
				{
					GameObject gameObject;
					if (jsonarr.textureid == 10)
					{
						gameObject = UnityEngine.Object.Instantiate<GameObject>(this.enemy);
					}
					else
					{
						gameObject = UnityEngine.Object.Instantiate<GameObject>(this.rawsprite);
					}
					gameObject.transform.position = new Vector3((float)jsonarr.posx, (float)jsonarr.posy, (float)jsonarr.posz);
					gameObject.transform.localScale = new Vector3((float)jsonarr.scalex, (float)jsonarr.scaley, (float)jsonarr.scalez);
					gameObject.transform.eulerAngles = new Vector3(gameObject.transform.eulerAngles.x, gameObject.transform.eulerAngles.y, (float)jsonarr.rotz);
					gameObject.GetComponent<SpriteRenderer>().sprite = texture[jsonarr.textureid];
					gameObject.GetComponent<SpriteRenderer>().color = new Color((float)jsonarr.colorr, (float)jsonarr.colorg, (float)jsonarr.colorb, (float)jsonarr.colora);
					if (jsonarr.hitbox)
					{
						if (jsonarr.textureid == 4)
						{
							gameObject.AddComponent<BoxCollider2D>();
							gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
							gameObject.AddComponent<ontriggerreturntomenu>();
						}
						else if (jsonarr.textureid == 10)
						{
							gameObject.AddComponent<BoxCollider2D>();
						}
						else
						{
							gameObject.AddComponent<BoxCollider2D>();
							gameObject.AddComponent<NavMeshModifier>().overrideArea = true;
							gameObject.GetComponent<NavMeshModifier>().area = 0;
						}
					}
					gameObject.SetActive(true);
				}
			}
			this.navmesh.BuildNavMesh();
			globalvars.canmove = true;
			globalvars.canshoot = true;
			return;
		}
		if (num != 1)
		{
			return;
		}
		foreach (loadlevel.jsonarr jsonarr2 in JsonConvert.DeserializeObject<List<loadlevel.jsonarr>>(File.ReadAllText(globalvars.editorcustomlevelpath + globalvars.createdmapname + ".json")))//except
		{
			int num2 = jsonarr2.type;
			if (num2 != 0)
			{
				if (num2 == 1)
				{
					if (jsonarr2.hitbox)
					{
						Vector3Int vector3Int = this.grid.WorldToCell(new Vector3((float)jsonarr2.posx, (float)jsonarr2.posy, (float)jsonarr2.posz));
						this.tilemapwhitboxes.SetTile(vector3Int, this.tiles[jsonarr2.textureid]);
						if (!spawngameobject.tileTags.ContainsKey(vector3Int))
						{
							spawngameobject.tileTags.Add(vector3Int, base.tag);
						}
						if (!spawngameobject.tilehitbox.ContainsKey(vector3Int))
						{
							spawngameobject.tilehitbox.Add(vector3Int, base.tag);
						}
					}
					else
					{
						Vector3Int vector3Int2 = this.grid.WorldToCell(new Vector3((float)jsonarr2.posx, (float)jsonarr2.posy, (float)jsonarr2.posz));
						this.tilemap.SetTile(vector3Int2, this.tiles[jsonarr2.textureid]);
						if (!spawngameobject.tileTags.ContainsKey(vector3Int2))
						{
							spawngameobject.tileTags.Add(vector3Int2, base.tag);
						}
					}
				}
			}
			else
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.rawsprite);
				gameObject2.transform.position = new Vector3((float)jsonarr2.posx, (float)jsonarr2.posy, (float)jsonarr2.posz);
				gameObject2.transform.localScale = new Vector3((float)jsonarr2.scalex, (float)jsonarr2.scaley, (float)jsonarr2.scalez);
				gameObject2.transform.eulerAngles = new Vector3(gameObject2.transform.eulerAngles.x, gameObject2.transform.eulerAngles.y, (float)jsonarr2.rotz);
				Debug.Log(jsonarr2.textureid);
				gameObject2.tag = "savable";
				gameObject2.SetActive(true);
				if (jsonarr2.hitbox)
				{
					GameObject gameObject3 = new GameObject("hitbox");
					gameObject3.SetActive(true);
					gameObject3.transform.parent = gameObject2.transform;
					gameObject3.gameObject.AddComponent<BoxCollider2D>();
				}
				gameObject2.GetComponent<SpriteRenderer>().sprite = texture[jsonarr2.textureid];
				gameObject2.GetComponent<SpriteRenderer>().color = new Color((float)jsonarr2.colorr, (float)jsonarr2.colorg, (float)jsonarr2.colorb, (float)jsonarr2.colora);
			}
		}
	}
}
