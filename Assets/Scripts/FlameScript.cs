using UnityEngine;

public class FlameScript : MonoBehaviour
{
    public int damage = 4;
    public float lifetime = 0.5f;
    public float burnDamage = 0.5f;
    public float burnDuration = 300f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }


    void OnCollisionEnter2D(Collision2D collision)
    {

        EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();

        if (enemy != null)
        {
            //Debug.Log("Bullet collided with enemy!");
            enemy.TakeDamage(damage);

            enemy.ApplyBurn(burnDamage,burnDuration);

            Destroy(gameObject);
        }


        if (collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }


    }


}
