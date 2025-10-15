using UnityEngine;

public class FloatAbout : MonoBehaviour
{
    //allow user to pick min and max X and Y speeds
    public float MinXVelocity = -4f;
    public float MaxXVelocity = 4f;
    public float MinYVelocity = -4f;
    public float MaxYVelocity = 4f;

    //our X and Y speeds
    public float XVelocity;
    public float YVelocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //calculate the random speeds in x and y
        XVelocity = Random.Range(MinXVelocity, MaxXVelocity);
        YVelocity = Random.Range(MinYVelocity, MaxYVelocity);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(XVelocity * Time.deltaTime * Vector2.right + YVelocity * Time.deltaTime * Vector2.up, Space.Self);
    }
}
