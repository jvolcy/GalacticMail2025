using UnityEngine;

public class WrapAround : MonoBehaviour
{
    [SerializeField]
    float MinX = -8f;
    public float MaxX = 8f;
    public float MinY = -5f;
    public float MaxY = +5f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //check if we hit the top
        if (transform.position.y > MaxY)
        {
            transform.position = new Vector2(transform.position.x, MinY);
        }

        //check if we hit the bottom
        if (transform.position.y < MinY)
        {
            transform.position = new Vector2(transform.position.x, MaxY);
        }

        //check if we hit the right
        if (transform.position.x > MaxX)
        {
            transform.position = new Vector2(MinX, transform.position.y);
        }

        //check if we hit the left
        if (transform.position.x < MinX)
        {
            transform.position = new Vector2(MaxX, transform.position.y);
        }
    }
}
