using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    InputAction moveInput;
    private Rigidbody2D playerBody;
    //private Vector3 playerMove;
    [SerializeField] float playerSpeed;
    public GameObject powerUpRef;
    public Vector2 startPosition;

    //sprite renderer reference
    private SpriteRenderer myRenderer;
    Vector2 playerMove;

    public AudioSource playerAudio;
    public AudioClip playerClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveInput = InputSystem.actions.FindAction("Move");
        playerBody = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        myRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {   //moving player with default input (WASD)

        playerMove = moveInput.ReadValue<Vector2>() * Time.fixedDeltaTime * playerSpeed;
        Vector2 newPosition = new Vector2(transform.position.x, transform.position.y);
        newPosition += playerMove * playerSpeed * Time.fixedDeltaTime;
        playerBody.MovePosition(newPosition);

        SpriteFlip();
    }

    void SpriteFlip()
    {
        if(playerMove.x < 0)
        { //if moving left, flip sprite
            myRenderer.flipX = true;
        }
        else if (playerMove.x > 0)
        { //if moving right, flip it back
            myRenderer.flipX = false;
        }
    }

    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {   //resets player when overlapping with anything tagged "Enemy"

            Debug.Log("Player hit hazard!");
            
            playerAudio.clip = playerClip;
            playerAudio.Play();

            transform.position = startPosition;
            playerSpeed = 15; //find a way to change it without it being hard set
            powerUpRef.SetActive(true);
        }
        if (other.gameObject.CompareTag("PowerUp"))
        {   //Speed boost power up for da player when overlapping

            Debug.Log("SPEED BOOST BITCH!");

            playerSpeed += 5;
            powerUpRef.SetActive(false);
                        
        }
    }
}
