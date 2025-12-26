using UnityEngine;

public class Enemy2 : MonoBehaviour
{
    void Update()
    {
        // ゆっくりと手前に進む
        transform.Translate(Vector3.back * 0.01f);
    }
}
