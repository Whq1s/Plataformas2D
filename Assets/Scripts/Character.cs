using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]private float vel;
    private Vector2 direction;
    [SerializeField]private float impulse;
    private Rigidbody2D rb;
    private Animator animator;
    public float circleRadius = 0.01f;
    public Vector2 low;
    public bool isOnFloor;
    public LayerMask floorLayer;
    //Carrots
    private int currentCarrots;
    public TMP_Text carrotsText;
    public int totalLevelCarrots;

    //getInitialPosition
    private Vector2 initialPosition;
    private bool isTouchingFloor;

    void Start(){
        isTouchingFloor = false;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        initialPosition = Vector2.zero;
        totalLevelCarrots = GameObject.FindGameObjectsWithTag("Carrot").Length;
        currentCarrots = 0;
        carrotsText.text = currentCarrots.ToString();
    }

    // Update is called once per frame
    void Update(){
        
    }

    void FixedUpdate(){
        rb.linearVelocity = new Vector2(vel * direction.x, rb.linearVelocityY);
        isOnFloor = Physics2D.OverlapCircle(transform.position+(Vector3)low, circleRadius, floorLayer);
        animator.SetBool("isOnFloor", isOnFloor);
    }
    public void Movement(InputAction.CallbackContext val){
        direction = val.ReadValue<Vector2>();
        if(direction.x > 0){
            transform.localEulerAngles = new Vector2(0, 0);
            animator.SetBool("isWalking", true);
        } else if(direction.x < 0){ 
            transform.localEulerAngles = new Vector2(0, 180);
            animator.SetBool("isWalking", true);

        } else animator.SetBool("isWalking", false);

    }

    void OnDrawGizmosSelected(){
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position + (Vector3)low, circleRadius);
    }

    public void Jump(InputAction.CallbackContext val){
        if (val.started && isOnFloor){
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.up * impulse);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)  {
        if(collision.transform.tag == "MainFloor" && initialPosition == Vector2.zero && !isTouchingFloor){
            isTouchingFloor = true;
            initialPosition = transform.position;
            Debug.Log(initialPosition);
        }
        if(collision.transform.tag == "Death"){
            GameManager.instance.CharacterDeath();
        }
        if(collision.transform.tag == "Carrot"){
            Destroy(collision.gameObject);
            currentCarrots++;
            carrotsText.text = currentCarrots.ToString();
        } if(collision.transform.tag == "FinishDoor" && currentCarrots == totalLevelCarrots){
            GameManager.instance.SwitchLevel();
        }
    }

    public void ResetCharacterPosition(){
        transform.position = initialPosition;
        transform.rotation = Quaternion.identity;
    }
}
