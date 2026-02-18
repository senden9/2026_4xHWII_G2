using UnityEngine;

public class TransformTest : MonoBehaviour
{
    public Transform tf;
    public float MovePerFrame;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 currentPos = tf.position;
        currentPos.y += MovePerFrame;
        tf.position = currentPos;
    }
}
