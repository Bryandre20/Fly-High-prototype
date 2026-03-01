using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoosterBehaviour : MonoBehaviour
{
    public float maxOffsetAbovePlayer = 5f;
    [SerializeField] private int pointValue = 10;
    [SerializeField] private float boostForce = 10f;

    public int GetPointValue() => pointValue;
    public float GetBoostForce() => boostForce;

    public void SyncWithPlayerY(float playerY)
    {
        float targetY = Mathf.Min(playerY + maxOffsetAbovePlayer, transform.position.y + 2f); // limit how far it can jump
        if (transform.position.y < targetY)
        {
            transform.position = new Vector3(transform.position.x, targetY, transform.position.z);
        }
    }
}
