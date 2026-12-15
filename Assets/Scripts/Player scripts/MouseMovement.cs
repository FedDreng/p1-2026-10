using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    
    private float mouseSensitivity;

    float xRotation = 0;
    float yRotation = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print(PlayerPrefs.GetFloat("mouseSensitivity"));
        //locking the player's curser to the middle of the screen + makes invisisble
        Cursor.lockState = CursorLockMode.Locked;
        
        mouseSensitivity = PlayerPrefs.GetFloat("mouseSensitivity") * 200;
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        //control rotation around x axis (look up and down)
        xRotation -= mouseY;

        //clamp the rotation so we can't over-rotate (like in real life)
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        //control rotation around y axis (look left and right)
        yRotation += mouseX;

        //applying both rotations
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}