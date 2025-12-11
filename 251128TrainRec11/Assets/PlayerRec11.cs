using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRec11 : MonoBehaviour
{
    Rigidbody playerRb;
    // Start is called before the first frame update
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            playerRb.AddForce(Vector3.right);
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            playerRb.AddForce(Vector3.left);
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            playerRb.AddForce(Vector3.forward);
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            playerRb.AddForce(Vector3.back);
        }
    }

}
