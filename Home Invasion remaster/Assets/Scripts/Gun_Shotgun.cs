using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using XInputDotNetPure;

public class Gun_Shotgun : MonoBehaviour
{
	public GameObject bulletPrefab;

	public Transform bulletSpawnPoint;

	public GameObject cursor;

	private float shootDelay = 1f;

	private float bulletSpeed = 250f;

	private float bulletLifetime = 2f;

	private float reloadtime = 4.7f;

	public AudioSource reloadsfx;

	public camerashake camerashakeobj;

	public AudioSource outofammo;

	private bool modified = false;

	private void Update()
	{
		if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).IsConnected)
        {
			if (!globalvars.paused && XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Triggers.Right > 0.3f && globalvars.canshoot && !reloadsfx.isPlaying && !globalvars.reloading)
			{
				if (globalvars.shotgunbulletsleft > 0)
				{
					Shoot();

					globalvars.canshoot = false;
					StartCoroutine(ResetShoot());
				}
				else if (globalvars.totalammo > 0)
				{
					StartCoroutine(Reload());
				}
				else
				{
					outofammo.Play();
				}
			}

			if (XInputDotNetPure.GamePad.GetState(PlayerIndex.One).Buttons.Y == ButtonState.Pressed && !globalvars.reloading && globalvars.shotgunbulletsleft <= 0 && globalvars.totalammo > 0)
			{
				StartCoroutine(Reload());
			}
			if (globalvars.shotgunbulletsleft <= 0 && !globalvars.reloading && globalvars.totalammo > 0)
			{
				StartCoroutine(Reload());
			}
		}
		else
        {
			if (!globalvars.paused && Input.GetKeyDown((KeyCode)globalvars.keybinds[5]) && globalvars.canshoot && !reloadsfx.isPlaying && !globalvars.reloading)
			{
				if (globalvars.shotgunbulletsleft > 0)
				{
					Shoot();

					globalvars.canshoot = false;
					StartCoroutine(ResetShoot());
				}
				else if (globalvars.totalammo > 0)
				{
					StartCoroutine(Reload());
				}
				else
				{
					outofammo.Play();
				}
			}

			if (Input.GetKeyDown((KeyCode)globalvars.keybinds[8]) && !globalvars.reloading && globalvars.shotgunbulletsleft < 2 && globalvars.totalammo > 0)
			{
				StartCoroutine(Reload());
			}
			if (Input.GetKeyDown((KeyCode)globalvars.keybinds[8]) && globalvars.shotgunbulletsleft < 2 && !globalvars.reloading && globalvars.totalammo > 0)
			{
				StartCoroutine(Reload());
			}
		}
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
		if (globalvars.totalammo - 2 < 0)
		{
			if (globalvars.totalammo - 2 < -2)
			{
				globalvars.totalammo = 0;
			}
			else
			{
				globalvars.totalammo = globalvars.totalammo + globalvars.shotgunbulletsleft;

				if (globalvars.shotgunbulletsleft > 0)
				{
					if (globalvars.totalammo - 2 < 0)
					{
						globalvars.shotgunbulletsleft = globalvars.totalammo;
						globalvars.totalammo = 0;
					}
					else
					{
						globalvars.totalammo = globalvars.totalammo - 2;
						globalvars.shotgunbulletsleft = 2;
					}
				}
			}
		}
		else
		{
			globalvars.totalammo = globalvars.totalammo + globalvars.shotgunbulletsleft;

			if (globalvars.shotgunbulletsleft > 0)
			{
				globalvars.totalammo = globalvars.totalammo - 2;
			}
			globalvars.shotgunbulletsleft = 2;
		}
		globalvars.canshoot = true;
		globalvars.reloading = false;
		modified = false;
	}

	private IEnumerator ResetShoot()
	{
		yield return new WaitForSeconds(shootDelay);
		globalvars.canshoot = true;
	}

	private void Shoot()
	{
		if (SceneManager.GetActiveScene().buildIndex == 8)
		{
			globalvars.tutorialgunshoot = true;
		}
		StartCoroutine(camerashakeobj.Shake(0.2f, 0.1f));
		Vector2 mousePosition = new Vector2(cursor.transform.position.x,cursor.transform.position.y);
		GameObject bullet1 = Instantiate(bulletPrefab, bulletSpawnPoint.position, Quaternion.identity);
		GameObject bullet2 = Instantiate(bulletPrefab, bulletSpawnPoint.position, Quaternion.identity);
		GameObject bullet3 = Instantiate(bulletPrefab, bulletSpawnPoint.position, Quaternion.identity);

		bullet1.SetActive(true);
		bullet2.SetActive(true);
		bullet3.SetActive(true);

		Vector2 direction = (mousePosition - (Vector2)bulletSpawnPoint.position).normalized;
		bullet1.transform.right = direction;
		bullet2.transform.right = Quaternion.Euler(0, 0, 15) * direction; // Adjust angle as needed
		bullet3.transform.right = Quaternion.Euler(0, 0, -15) * direction; // Adjust angle as needed

		Rigidbody2D rb1 = bullet1.GetComponent<Rigidbody2D>();
		Rigidbody2D rb2 = bullet2.GetComponent<Rigidbody2D>();
		Rigidbody2D rb3 = bullet3.GetComponent<Rigidbody2D>();

		rb1.velocity = direction * bulletSpeed;
		rb2.velocity = (Quaternion.Euler(0, 0, 15) * direction) * bulletSpeed; // Adjust speed as needed
		rb3.velocity = (Quaternion.Euler(0, 0, -15) * direction) * bulletSpeed; // Adjust speed as needed

		Destroy(bullet1, bulletLifetime);
		Destroy(bullet2, bulletLifetime);
		Destroy(bullet3, bulletLifetime);
		if (!globalvars.noreload)
        {
			globalvars.shotgunbulletsleft = globalvars.shotgunbulletsleft - 1;
		}

		return;
	}
}
