using UnityEngine;

public class EnemyBullet : MonoBehaviour
{

    public float speed = 6f;
    public float damage = 10f;
    public float lifetime = 4f;

    private Rigidbody2D rb;

  
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * speed;
        Destroy(gameObject, lifetime);
    }



	void OnCollisionEnter2D(Collision2D collision)
	{
		
        playerScript player = collision.gameObject.GetComponent<playerScript>();
		
		if(player != null)
		{
			player.TakeDamage((int)damage);
			Destroy(gameObject);
		}


		if(collision.gameObject.CompareTag("Wall"))
		{
			Destroy(gameObject);
		}

	
	}


}
