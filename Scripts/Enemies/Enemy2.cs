using UnityEngine;
using System.Collections;

public class Enemy2 : MonoBehaviour
{
    [SerializeField] Transform centerShotpoint;
    [SerializeField] GameObject bulletPrefab;

    [SerializeField] GameObject deathEffect;

    Animator anim;
    GameObject player;

    [SerializeField] GameObject bulletDrop;
    float speed = 2f;
    bool isChasing = false;
    int health = 3;
    BoxCollider col;


    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        col = GetComponent<BoxCollider>();
        anim = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        if (isChasing == true && player != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
            transform.LookAt(player.transform.position);
        }
        else
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
    }

    private IEnumerator Behavior()
    {
        while (true)
        {
            yield return new WaitForSeconds (2f);
            speed = 0f;;
            Instantiate(bulletPrefab, centerShotpoint.position, centerShotpoint.rotation);
            yield return new WaitForSeconds(2f);
            Instantiate(bulletPrefab, centerShotpoint.position, centerShotpoint.rotation);
            yield return new WaitForSeconds(2f);
            Instantiate(bulletPrefab, centerShotpoint.position, centerShotpoint.rotation);
            yield return new WaitForSeconds(2.5f);
            speed = 2f;

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if( other.gameObject.CompareTag("Chase Zone"))
        {
            isChasing = true;
            StartCoroutine(Behavior());
        }
        if (other.gameObject.CompareTag("Bullet"))
        {
            Destroy(other.gameObject);
            health -= 1;
            anim.Play("enemy1_hurt");
            if (health <= 0)
            {
                col.enabled = false;
                PlayerStats.score += 30;
                Instantiate(bulletDrop, transform.position, transform.rotation);
                Instantiate(deathEffect, transform.position, transform.rotation);
                Destroy(gameObject, 0.1f);
            }
        }
    }
}
