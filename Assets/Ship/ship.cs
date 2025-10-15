using UnityEngine;

public class ship : MonoBehaviour
{
    /*
    enum ShipState { Landed, Flying, Exploded };
    ShipState state = ShipState.Landed;
    */

    /*
     * state = 0 means landed
     * state = 1 means flying
     * state = 2 means exploded
     */
    int state;
    const int LANDED = 0;
    const int FLYING = 1;
    const int EXPLODED = 2;

    public float speed = 4f;
    Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //set the default state to landed
        state = LANDED;
        animator = GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    { 

        //state machine for user input
        if (state == LANDED)
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetAxis("Vertical") > 0.5)
            {
                state = FLYING;      //flying
                animator.Play("Landed");
            }


        //steering state machine
        if (state == LANDED || state == FLYING)
        {

            float horizontalAxis = -Input.GetAxis("Horizontal");
            float maxSpeed = 90f;
            transform.Rotate(0f, 0f, horizontalAxis * maxSpeed * Time.deltaTime);
        }


        //state machine for translating
        if (state == FLYING)
        {
            //here I want to move forward
            transform.Translate(speed * Time.deltaTime * Vector2.right);
            animator.Play("Flying");
        }
    }
}
