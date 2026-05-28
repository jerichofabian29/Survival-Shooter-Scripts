using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System;

public class Enemy4 : MonoBehaviour
{
     
    [SerializeField] float speed = 15f;
    [SerializeField] int health = 5;
    Rigidbody rb;
    Collider col;
    private bool isChasing = false;

    Ray ray;
    [SerializeField] RaycastHit hit;
    [SerializeField] List<Transform> raycastPoints = new List<Transform>();
    [SerializeField] float rayLength = 25f;

    [SerializeField] GameObject deathEffect;

    [SerializeField] GameObject bulletDrop;
    Animator anim;
    GameObject player;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        col = GetComponent<Collider>();

        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        foreach (Transform point in raycastPoints)
        {
            ray = new Ray(point.position, point.forward);
            Debug.DrawRay(point.position, point.forward * rayLength, Color.red);

            if (Physics.Raycast(ray, out hit, rayLength))
            {
                if (hit.collider.gameObject.CompareTag("Player"))
                {
                    isChasing = true;
                }
            }
        }

        if(isChasing)
        {
            Vector3 direction = (player.transform.position - transform.position).normalized;
            transform.LookAt(player.transform.position);
            rb.MovePosition(transform.position + transform.forward * speed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            Destroy(other.gameObject);
            health -= 1;
            isChasing = true;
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
            speed = 15f;
        }
    }
}
