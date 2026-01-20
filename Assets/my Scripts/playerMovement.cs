using System;
using System.Collections;
using UnityEngine;

public class playerMovement : MonoBehaviour
{

    public float verticalSpeed;
    public float horizontalSpeed;
    public float maxSpeed;
    // public float rotationSpeed;
    private Rigidbody2D playerRigidbody;
    private SpriteRenderer playerSpriteRenderer;
    private float angleOfPlane = 360;


    private void checkInputs()
    {
        if (Input.GetKey("w"))
            playerRigidbody.AddForceY(verticalSpeed);

        if (Input.GetKey("s"))
            playerRigidbody.AddForceY(-verticalSpeed);

        if (Input.GetKey("left"))
            playerRigidbody.AddForceX(-horizontalSpeed);

        if (Input.GetKey("right"))
            playerRigidbody.AddForceX(horizontalSpeed);
    }

    private void normalizeVelocity()
    {
        Vector2 playerVelocity = playerRigidbody.linearVelocity;
        if (playerVelocity.magnitude > maxSpeed)
        {
            playerVelocity.Normalize();
            playerRigidbody.linearVelocity = playerVelocity * maxSpeed;
        }
    }

    private void rotatePlane()
    {
        if (Input.GetKeyDown("r"))
        {
            angleOfPlane += 90;
            
            playerSpriteRenderer.transform.rotation = Quaternion.AngleAxis(angleOfPlane, Vector3.forward);
        }

        if (Input.GetKeyDown("/"))
        {
            angleOfPlane -= 90;

            playerSpriteRenderer.transform.rotation = Quaternion.AngleAxis(angleOfPlane, Vector3.forward);
        }

        // Vector2 playerVelocity = playerRigidbody.linearVelocity;
        // playerVelocity.Normalize();
        // float angleRad = Mathf.Atan2(playerVelocity.y, playerVelocity.x);
        // float angleDeg = angleRad * Mathf.Rad2Deg - 90;
        // playerSpriteRenderer.transform.rotation = Quaternion.AngleAxis(angleDeg, Vector3.forward);
        // // transform.rotation = Quaternion.AngleAxis(angleDeg, Vector3.forward);
    }

    private void resetPlayerPosition()
    {
        if (Input.GetKeyDown("r"))
        {
            Vector2 origin = new Vector2(0.0f, 0.0f);
            transform.position = origin;
            playerRigidbody.linearVelocity = Vector2.zero;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
        playerSpriteRenderer = GetComponent<SpriteRenderer>();
       // angleOfPlane = transform.rotation.z;

    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log(playerRigidbody.linearVelocity);
        rotatePlane();
        normalizeVelocity();
        //resetPlayerPosition();
        checkInputs();
    }
}
