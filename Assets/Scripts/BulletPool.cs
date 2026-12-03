using UnityEngine;
using System.Collections.Generic;

public class BulletPool : MonoBehaviour
{
    public GameObject bulletPrefab;
    public int initialPoolSize = 20;

    private Stack<Bullet> bulletPool = new Stack<Bullet>();

   // private Queue<GameObject> bulletPool = new Queue<GameObject>();



    void Start()
    {
        //Create bullets in advance
        for(int i = 0; i < initialPoolSize; i++)
        {
            CreateBullet();
        }
    }

    void CreateBullet()
    {
        GameObject obj = Instantiate(bulletPrefab, transform);
        Bullet bullet = obj.GetComponent<Bullet>();
        bullet.SetPool(this);
        obj.SetActive(false);
        bulletPool.Push(bullet);

       /* GameObject bullet = Instantiate(bulletPrefab);
        bullet.SetActive(false);
        bulletPool.Enqueue(bullet);*/
    }

    public GameObject GetBullet(Vector2 position, Quaternion rotation)
    {
        //Create another bullet if the pool is emtpy

        if(bulletPool.Count == 0)
        {
            CreateBullet();
        }

        Bullet bullet = bulletPool.Pop();

        bullet.transform.SetPositionAndRotation(position, rotation);
        bullet.gameObject.SetActive(true);

        return bullet.gameObject;

       /* GameObject bullet = bulletPool.Dequeue();
        bullet.transform.position = position;
        bullet.transform.rotation = rotation;

        bullet.SetActive(true);

        // Add it back to end of the queue

        bulletPool.Enqueue(bullet);

        return bullet;*/


    }

    public void ReturnBullet(Bullet bullet)
    {
        if(!bullet.gameObject.activeSelf)
        {
            return;
        }

        bullet.gameObject.SetActive(false);
        bulletPool.Push(bullet);
    }

 
    
}
