using UnityEngine;

public class CameraRotation : MonoBehaviour
{
    [Header("Camera Parameters")]
    [SerializeField] private float senX;
    [SerializeField] private float senY;
    [SerializeField] private Transform _cameraTransform;

    private float yRotation;
    private float xRotation;    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        yRotation += Input.GetAxisRaw("Mouse X") * Time.deltaTime * senX;
        xRotation -= Input.GetAxisRaw("Mouse Y") * Time.deltaTime * senY;     

        xRotation = Mathf.Clamp(xRotation, -75f, 75f);
        
        _cameraTransform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        transform.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}
