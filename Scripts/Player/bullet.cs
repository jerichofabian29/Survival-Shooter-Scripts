using UnityEngine;
using System.Collections;

public class bullet : MonoBehaviour
{

    [SerializeField] float speed = 20f;
    [SerializeField] GameObject particleEffect;
    void Start()
    {
        StartCoroutine(DestroyBullet());
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
        //if(transform.position.z > 45 || transform.position.z < -14 || transform.position.x < -22 || transform.position.x > 36)
        //{
        //    Destroy(gameObject);
        //}
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy") || other.gameObject.CompareTag("Wall"))
        {
            if(particleEffect != null)
            {
                Instantiate(particleEffect, transform.position, transform.rotation);
            }
            Destroy(gameObject);
        }
    }



    private IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }
}
