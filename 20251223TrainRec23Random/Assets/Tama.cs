using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public float speed;

    private float timer;
    private float timeLimit = 1;

    // Start is called before the first frame update
    void Start()
    {
        speed = Random.Range(0.01f, 0.5f) ;

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward*speed);

        timer += Time.deltaTime;
        if (timer > timeLimit)
        {
            Destroy(gameObject);

        }
    }

private void OnCollisionEnter(Collision collision)
    {
            Destroy(gameObject);
         
        }
    
}
