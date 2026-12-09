using UnityEngine;
using UnityEngine.InputSystem;

// code from WASD_rb_new 

public class PlayerMover : MonoBehaviour
{
    
    // Vairables:

    public Rigidbody2D rb;   // the body of the object. can find in unity
    
    public float moveSpeed; // setting of how fast you move
    
    private Vector2 moveDirection; // what moves you when you press a key
    
    public InputActionReference move;
    
    public GameManagerS gm;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      rb = GetComponent<Rigidbody2D>();  
    }

    // Update is called once per frame
    void Update()
    {
        moveDirection = move.action.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveDirection.x * moveSpeed, moveDirection.y * moveSpeed);
    }
   /* public void onTriggetEnter2D(Collider2D collision)
    {
        D
    }*/

   // maybe a part of respawning when spike public void onTriggetEnter2D(Collider2D collision){}

}