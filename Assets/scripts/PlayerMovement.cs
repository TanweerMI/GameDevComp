using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour {

    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    public Animator animator;
    Vector2 moveDirection;
    public AudioSource audioSource;
    public AudioClip clip;
    public KeyCode resetScene;

    // Start is called before the first frame update
    void Start() {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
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

        if (rb.velocity.x < 0)
        {
            animator.SetFloat("Speed", rb.velocity.x);
            animator.SetFloat("SpeedY", -5);
            animator.SetBool("Left", true);
        }
        else if (rb.velocity.x > 0)
        {
            animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
            animator.SetFloat("SpeedY", 5);
            animator.SetBool("Left", false);
        }
        else if (rb.velocity.y > 0)
        {
            animator.SetFloat("SpeedY", Mathf.Abs(rb.velocity.y));
            animator.SetFloat("Speed", 5);
            animator.SetBool("Left", false);
        }
        else if (rb.velocity.y < 0)
        {
            animator.SetFloat("SpeedY", rb.velocity.y);
            animator.SetFloat("Speed", -5);
            animator.SetBool("Left", true);
        }
        else
        {
            animator.SetFloat("SpeedY", 0);
            animator.SetFloat("Speed", 0);
        }

        if (Input.GetKeyDown(resetScene))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

	void FixedUpdate() {
        
        rb.velocity = new Vector2(moveDirection.x * moveSpeed, moveDirection.y * moveSpeed); 
	}
}
