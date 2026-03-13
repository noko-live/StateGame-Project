using UnityEngine;

public class PlayersScript : MonoBehaviour
{
    KeyCode keyUp = KeyCode.W;
    KeyCode keyDown = KeyCode.S;
    KeyCode keyLeft = KeyCode.A;
    KeyCode keyRight = KeyCode.D;

    float speed = 300f;
    Rigidbody playerRB;

    public enum playerStates
    {
        None,
        Stealthed,
        Camoflauged,
        Attack
    }



    void Start()
    {
        playerRB = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        Vector3 myInput = Vector3.zero;

        if (Input.GetKey(keyLeft)) { myInput += Vector3.left; }
        if (Input.GetKey(keyRight)) { myInput += Vector3.right; }
        if (Input.GetKey(keyUp)) { myInput += Vector3.up; }
        if (Input.GetKey(keyDown)) { myInput += Vector3.down; }

        myInput = new Vector3(myInput.x * speed * Time.fixedDeltaTime, 0f,myInput.y* speed * 1.5f *  Time.fixedDeltaTime);
        playerRB.linearVelocity = myInput;
    }
}
