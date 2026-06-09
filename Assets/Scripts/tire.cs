using UnityEngine;

[RequireComponent(typeof(WheelCollider))]
public class tire : MonoBehaviour
{
    [SerializeField] bool isFrontTire = false;
    [SerializeField] float torque = 1500f;

    WheelCollider wheel;
    
    private void Start()
    {
        wheel = GetComponent<WheelCollider>();
    }

    private void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.W))
        {
            wheel.motorTorque = torque;
        }
        if (Input.GetKey(KeyCode.S))
        {
            wheel.motorTorque = -1f * torque;
        }

        if (isFrontTire)
        {
            if (Input.GetKey(KeyCode.A))
            {
                //transform.localRotation =  Quaternion.Euler(new Vector3(0,-45f,0));
            }
            else if (Input.GetKey(KeyCode.D))
            {
                //transform.localRotation = Quaternion.Euler(new Vector3(0,45f,0));
            }
            else
            {
                //transform.localRotation = Quaternion.Euler(Vector3.zero);
            }
            
            
        }
    }
}
