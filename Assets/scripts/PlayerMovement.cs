using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour {

    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    Vector2 moveDirection;
    public AudioSource audioSource;
    public AudioClip clip;

    // Start is called before the first frame update
    void Start() {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update() {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        //.normalize just normalizes the resultant, else vector addition will take place
        moveDirection = new Vector2(moveX, moveY).normalized;
        if (rb.velocity.x == 0 && rb.velocity.y == 0)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
    }

	void FixedUpdate() {
        
        rb.velocity = new Vector2(moveDirection.x * moveSpeed, moveDirection.y * moveSpeed); 
	}
}
