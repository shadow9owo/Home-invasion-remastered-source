using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using XInputDotNetPure;

public class Gun_AR : MonoBehaviour
{
	public GameObject bulletPrefab;

	public Transform bulletSpawnPoint;

	public GameObject cursor;

	private float shootDelay = 0.12f;

	private float bulletSpeed = 250f;

	private float bulletLifetime = 2f;

	public AudioSource outofammo, reloadsfx;

	private float reloadtime = 4.7f;

	private bool modified = false;

	public camerashake camerashakeobj;

	private void Update()
	{
		if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
			if (!globalvars.paused && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Triggers.Right > 0.3f && globalvars.canshoot && !globalvars.reloading)
			{
				if (globalvars.arbulletsleft <= 0)
				{
					if (globalvars.totalammo <= 0)
					{
						outofammo.Play();
					}
				}
				else
				{
					Shoot();

					if (globalvars.arbulletsleft <= 0)
					{
						StartCoroutine(Reload());
					}

					globalvars.canshoot = false;
					StartCoroutine(ResetShoot());
				}
			}
			if (!globalvars.paused && !globalvars.dead)
			{
				if (globalvars.arbulletsleft <= 0 && globalvars.totalammo > 0 && !globalvars.reloading)
				{
					StartCoroutine(Reload());
				}
				if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.Y == ButtonState.Pressed && !globalvars.reloading && globalvars.arbulletsleft < 30)
				{
					StartCoroutine(Reload());
				}
			}
		}
		else
        {
			if (!globalvars.paused && Input.GetKey((KeyCode)globalvars.keybinds[5]) && globalvars.canshoot && !globalvars.reloading)
			{
				if (globalvars.arbulletsleft <= 0)
				{
					if (globalvars.totalammo <= 0)
					{
						outofammo.Play();
					}
				}
				else
				{
					Shoot();

					if (globalvars.arbulletsleft <= 0)
					{
						StartCoroutine(Reload());
					}

					globalvars.canshoot = false;
					StartCoroutine(ResetShoot());
				}
			}
			if (!globalvars.paused && !globalvars.dead)
			{
				if (globalvars.arbulletsleft <= 0 && globalvars.totalammo > 0 && !globalvars.reloading)
				{
					StartCoroutine(Reload());
				}
				if (Input.GetKeyDown((KeyCode)globalvars.keybinds[8]) && !globalvars.reloading && globalvars.arbulletsleft < 30)
				{
					StartCoroutine(Reload());
				}
			}
		}
	}

	private IEnumerator ResetShoot()
	{
		yield return new WaitForSeconds(shootDelay);
		globalvars.canshoot = true;
	}

	private IEnumerator Reload()
	{
		if (modified || globalvars.totalammo < 1)
        {
			yield break;
        }
		modified = true;
		globalvars.reloading = true;
		reloadsfx.Play();
		yield return new WaitForSeconds(reloadtime);
		if (globalvars.totalammo - 30 < 0)
		{
			if (globalvars.totalammo - 30 < -29)
			{
				globalvars.totalammo = 0;
			}
			else
			{
				globalvars.totalammo = globalvars.totalammo + globalvars.arbulletsleft;

				if (globalvars.arbulletsleft > 0)
				{
					if (globalvars.totalammo - 30 < 0)
					{
						globalvars.arbulletsleft = globalvars.totalammo;
						globalvars.totalammo = 0;
					}
					else
					{
						globalvars.totalammo = globalvars.totalammo - 30;
						globalvars.arbulletsleft = 30;
					}
				}
			}
		}
		else
		{
			globalvars.totalammo = globalvars.totalammo + globalvars.arbulletsleft;

			if (globalvars.arbulletsleft > 0)
			{
				globalvars.totalammo = globalvars.totalammo - 30;
			}
			globalvars.arbulletsleft = 30;
		}
		globalvars.canshoot = true;
		globalvars.reloading = false;
		modified = false;
	}

	private void Shoot()
	{
		StartCoroutine(camerashakeobj.Shake(0.2f, 0.05f));

		Vector2 vector = new Vector2(cursor.transform.position.x, cursor.transform.position.y);
		GameObject gameObject = Object.Instantiate(bulletPrefab, bulletSpawnPoint.position, Quaternion.identity);
		gameObject.SetActive(true);

		Vector2 normalized = (vector - (Vector2)bulletSpawnPoint.position).normalized;
		gameObject.transform.right = normalized;

		Rigidbody2D component = gameObject.GetComponent<Rigidbody2D>();
		component.velocity = normalized * bulletSpeed;

		Object.Destroy(gameObject, bulletLifetime);

		if (!globalvars.noreload)
        {
			globalvars.arbulletsleft = globalvars.arbulletsleft - 1;
		}

		return;
	}
}
