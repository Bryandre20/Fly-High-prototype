using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveBack : MonoBehaviour
{
    public float speed = 30f;
    //private PlayerController playerControllerScript;
    private float backBound = -10;
    // Start is called before the first frame update
    void Start()
    {
        //playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        /*if (playerControllerScript.gameOver == false)
        {
            if (playerControllerScript.doubleSpeed)
            {
                transform.Translate(Vector3.left * Time.deltaTime * (speed * 2));
            }
            else
            {*/
                transform.Translate(Vector3.back * Time.deltaTime * speed);
        /*}
        }*/
        if (transform.position.z < backBound && (gameObject.CompareTag("Boost") 
                                                || gameObject.CompareTag("Boost10") 
                                                || gameObject.CompareTag("Boost20")))
        {
            Destroy(gameObject);
        }
    }
}
