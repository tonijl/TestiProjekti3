using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
	public int damage = 25;
	public float lifetime = 3f;

	private Coroutine lifetimeCoroutine;

	private BulletPool pool;


	public void SetPool(BulletPool bulletPool)
	{
		pool = bulletPool;
	}

	void Deactivate()
	{
		Rigidbody2D rb = GetComponent<Rigidbody2D>();

		if(rb != null)
		{
			rb.linearVelocity = Vector2.zero;
			rb.angularVelocity = 0f;
		}


		if(pool != null)
		{
			pool.ReturnBullet(this);
		}
		else
		{
			gameObject.SetActive(false);
		}
	}


	void OnEnable()
	{
		lifetimeCoroutine = StartCoroutine(LifetimeRoutine());
	}

	IEnumerator LifetimeRoutine()
	{
		yield return new WaitForSeconds(lifetime);
        //gameObject.SetActive(false);
        Deactivate();
    }

	void OnDisable()
	{
		if(lifetimeCoroutine != null)
		{
			StopCoroutine(lifetimeCoroutine);
			lifetimeCoroutine = null;
		}
	}


	
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   /* void Start()
    {
        Destroy(gameObject, lifetime);
    }*/
	
	
	void OnCollisionEnter2D(Collision2D collision)
	{
		
		EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();
		
		if(enemy != null)
		{
			//Debug.Log("Bullet collided with enemy!");
			enemy.TakeDamage(damage);
			//gameObject.SetActive(false);
			Deactivate();
			return;
			//Destroy(gameObject);
		}


		if(collision.gameObject.CompareTag("Wall"))
		{
            //Destroy(gameObject);
            //gameObject.SetActive(false);
            Deactivate();
        }

	
	}


}
