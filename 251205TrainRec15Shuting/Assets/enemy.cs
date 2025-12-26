using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.back * 0.1f);
    }

    // ← ここに書く(Update の外)
private void OnCollisionEnter(Collision collision)  // 衝突した時だけ実行 ✅
{
    // Destroy(gameObject);
}

}
