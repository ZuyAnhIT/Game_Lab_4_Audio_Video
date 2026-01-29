using UnityEngine;

public class SpinCube : MonoBehaviour
{
    public float speed = 100f;

    void Update()
    {
        // Xoay vật thể quanh trục Y (trục thẳng đứng)
        transform.Rotate(0, speed * Time.deltaTime, 0);
    }
}