using Unity.VisualScripting;
using UnityEngine;

public class Enemy1 : MonoBehaviour
{

    [SerializeField] float speed = 5f;
    GameObject player;
    bool startChasing = false;
    Rigidbody rb;
    [SerializeField] int health = 3;
    Animator anim;

    [SerializeField] GameObject bulletDrop;
    BoxCollider col;

    [SerializeField] GameObject deathEffect;

    void Start()
    {
        anim = GetComponent<Animator>();
        col = GetComponent<BoxCollider>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        
        if (startChasing == true && player != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
            transform.LookAt(player.transform.position);
        }
        else
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Chase Zone"))
        {
            startChasing = true;
        }
        if (other.gameObject.CompareTag("Bullet"))
        {
            Destroy(other.gameObject);
            health -= 1;
            anim.Play("enemy1_hurt");
            if (health <= 0)
            {
                col.enabled = false;
                PlayerStats.score += 10;
                Instantiate(bulletDrop, transform.position, transform.rotation);
                Instantiate(deathEffect, transform.position, transform.rotation);
                Destroy(gameObject, 0.1f);
            }
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            speed = 0;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            speed = 5f;
        }
    }
}