using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float rotationSpeed = 100f;   // how fast the player tilts
    public float diveMultiplier = 1.5f;  // faster fall when diving
    public float resistMultiplier = 0.5f; // slower fall when resisting

    public AudioSource audioSource;   // Reference to AudioSource
    public AudioClip ringGrabSound;   // Ring grab sound effect
    public AudioClip endGameSound;    // Player touched ground sound

    private Rigidbody playerRb;
    //public float gravityModifier;
    public float moveSpeed = 350.0f;
    private float horizontalInput;
    private float xRange = 900;
    public float boostForce = 40f;
    private Quaternion baseRotation;


    // Start is called before the first frame update
    void Start()
    {
        baseRotation = transform.rotation;
        playerRb = GetComponent<Rigidbody>();
        //Physics.gravity *= gravityModifier;
    }

    // Update is called once per frame
    void Update()
    {
        // Check for left and right bounds
        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }

        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }

        // Player movement left to right
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * Time.deltaTime * moveSpeed * horizontalInput);

        float tiltAngle = 0f;

        if (Input.GetKey(KeyCode.W))
        {
            tiltAngle = 30f; // forward dive relative to base
        }
        else if (Input.GetKey(KeyCode.S))
        {
            tiltAngle = -30f; // lean back relative to base
        }

        // Apply tilt relative to base rotation
        Quaternion targetRotation = baseRotation * Quaternion.Euler(tiltAngle, 0f, 0f);

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * rotationSpeed
        );
    }

    void FixedUpdate()
    {
        // Adjust fall speed based on input
        if (Input.GetKey(KeyCode.W))
        {
            playerRb.linearVelocity += Vector3.down * diveMultiplier * Time.fixedDeltaTime;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            playerRb.linearVelocity += Vector3.up * resistMultiplier * Time.fixedDeltaTime;
        }
        else
        {
            // Normal fall (gravity handles it)
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            Debug.Log("Player touched the floor — Game Over!");
            // Play the sound
            audioSource.PlayOneShot(endGameSound);
            GameManager.Instance.EndGame();
        }

        BoosterBehaviour boosterP = other.GetComponent<BoosterBehaviour>();
        boosterP = other.GetComponentInParent<BoosterBehaviour>();
        if (other.CompareTag("Boost") || other.CompareTag("Boost10") || other.CompareTag("Boost20"))
        {
	        // Play the sound
            audioSource.PlayOneShot(ringGrabSound);

            Debug.Log("Player passed through the ring!");
            GameManager.Instance.AddScore(boosterP.GetPointValue());
            GameManager.Instance.ShowFloatingScore(boosterP.GetPointValue());
            Destroy(other.gameObject);
            playerRb.linearVelocity = new Vector3(playerRb.linearVelocity.x, 0f, playerRb.linearVelocity.y);
            playerRb.AddForce(Vector3.up * boosterP.GetBoostForce(), ForceMode.Impulse);

            BoosterBehaviour[] allBoosters = Object.FindObjectsByType<BoosterBehaviour>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

            foreach (BoosterBehaviour booster in allBoosters)
            {
                booster.SyncWithPlayerY(playerRb.position.y);
            }
        } 

    }

}
