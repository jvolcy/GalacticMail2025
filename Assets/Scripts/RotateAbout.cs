using UnityEngine;

public class RotateAbout : MonoBehaviour
{
    [SerializeField] float MinRotateSpeed = -90;
    [SerializeField] float MaxRotateSpeed = 90;

    float rotateSpeed;  //our actual speed of rotation

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rotateSpeed = Random.Range(MinRotateSpeed, MaxRotateSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
    }
}
