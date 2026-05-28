using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
public class Enemy3 : MonoBehaviour
{

    [SerializeField] List<Transform> shotpoints;

    [SerializeField] GameObject bulletPrefab;
    [SerializeField] GameObject deathEffect;

    Animator anim;
    GameObject player;
    bool startChasing = false;

    [SerializeField] GameObject bulletDrop;
    [SerializeField] float speed = 3f;
    int health = 5;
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
                Instantiate(bulletDrop, transform.position, transform.rotation);
                Instantiate(deathEffect, transform.position, transform.rotation);
                for (int i = 0; i < shotpoints.Count; i++)
                {
                    Instantiate(bulletPrefab, shotpoints[i].position, shotpoints[i].rotation);
                }
                PlayerStats.score += 50;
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
            speed = 2f;
        }
    }
}
