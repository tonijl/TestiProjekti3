using UnityEngine;

public class BossLaser : MonoBehaviour
{
    [SerializeField] private GameObject warningBeam;
    [SerializeField] private GameObject activeBeam;
    [SerializeField] private BoxCollider2D laserHitbox;
    [SerializeField] private float beamLength = 20f;



    [Header("Damage")]
    [SerializeField] private int damage = 75;

    private bool isFiring = false;

    private void Start()
    {

        warningBeam.transform.localPosition = new Vector3(beamLength / 2f, 0f, 0f);
        activeBeam.transform.localPosition = new Vector3(beamLength / 2f, 0f, 0f);
        laserHitbox.transform.localPosition = new Vector3(beamLength / 2f, 0f, 0f);
        laserHitbox.size = new Vector2(beamLength, 0.5f);



        warningBeam.SetActive(true);
        activeBeam.SetActive(false);

        laserHitbox.enabled = false;
    }



    public void Fire()
    {
        warningBeam.SetActive(false);
        activeBeam.SetActive(true);

        laserHitbox.enabled = true;

        isFiring = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        Debug.Log("Laser has touched: " + other.name);

        if (!isFiring) return;

        if(other.CompareTag("Player"))
        {
            //other.GetComponent<PlayerHealth>()?.TakeDamage(damage);
            playerScript player = other.gameObject.GetComponent<playerScript>();

            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!isFiring) return;

        if (other.CompareTag("Player"))
        {
            //other.GetComponent<PlayerHealth>()?.TakeDamage(damage);
            playerScript player = other.gameObject.GetComponent<playerScript>();

            if (player != null)
            {
                player.TakeDamage((int)damage);
            }
        }


    }


}
