using UnityEngine;

[RequireComponent(typeof(WheelCollider))]
public class tire : MonoBehaviour
{
    [SerializeField] bool isFrontTire = false;
    [SerializeField] float torque = 1500f;
    [SerializeField] float brakeTorque = 3000f;
    [SerializeField] float maxSteerAngle = 45f;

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
        else if (Input.GetKey(KeyCode.S))
        {
            wheel.motorTorque = -1f * torque;
        }
        else
        {
            wheel.motorTorque = 0f;
        }

        if (Input.GetKey(KeyCode.Space))
        {
            wheel.brakeTorque = brakeTorque;
        }
        else
        {
            wheel.brakeTorque = 0f;
        }

        if (isFrontTire)
        {
            float steerInput = 0f;

            if (Input.GetKey(KeyCode.A))
            {
                steerInput = -1f;
            }
            else if (Input.GetKey(KeyCode.D))
            {
                steerInput = 1f;
            }

            wheel.steerAngle = steerInput * maxSteerAngle;
        }
    }
}
