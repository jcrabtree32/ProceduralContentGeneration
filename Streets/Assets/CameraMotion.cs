using UnityEngine;

public class CameraMotion : MonoBehaviour
{
    public float moveSpeed = 7.0f;
    public float rotateSpeed = 90.0f; 

    void Update()
    {
        //How to move
        float dx = Input.GetAxis("Horizontal"); // A/D or Left/Right arrows
        float dz = Input.GetAxis("Vertical");   // W/S or Up/Down arrows

        Vector3 move = new Vector3(dx, 0, dz);
        transform.Translate(move * moveSpeed * Time.deltaTime, Space.Self);

        //How to rotate
        if (Input.GetKey(KeyCode.Q))
        {
            transform.Rotate(0, -rotateSpeed * Time.deltaTime, 0);
        }
        if (Input.GetKey(KeyCode.E))
        {
            transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);
        }

        //This creates the up down movement
        if (Input.GetKey(KeyCode.R))
        {
            transform.Translate(Vector3.up * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.F))
        {
            transform.Translate(Vector3.down * moveSpeed * Time.deltaTime, Space.World);
        }
    }
}