using System.Text.RegularExpressions;
using UnityEngine;
public class PlayerControler : MonoBehaviour
{
    Animator anim;
    public float heroSpeed = 3f;
    public float jumpForce = 6f;
    public LayerMask layersToTest;
    Rigidbody2D rgBody;
    bool diractionRight = true;

    public Transform startPoint;

    private bool onGround = true;
    //[SerializeField] private Transform groundCheck;
    //[SerializeField] private LayerMask groundLayer;
    public Transform groundTester;
    private float radius = 0.1f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        rgBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    [System.Obsolete]
    void Update()
    {
        if (anim.GetCurrentAnimatorStateInfo(0).IsName("CactusContact"))
        {
            rgBody.velocity = Vector2.zero;
            // rgBody.velocity = new Vector2(0,0);
            return;
        }
        float horizontalMove = Input.GetAxis("Horizontal");
        rgBody.velocity = new Vector2(horizontalMove * heroSpeed, rgBody.velocity.y);
        rgBody.freezeRotation = true;

        onGround = Physics2D.OverlapCircle(groundTester.position, radius, layersToTest);
        if (Input.GetKeyDown(KeyCode.Space) && onGround == true)
        {
            anim.SetTrigger("jump");
            rgBody.velocity = new Vector2(rgBody.velocity.x, jumpForce);
        }

        anim.SetFloat("speed", Mathf.Abs(horizontalMove));
        if ( horizontalMove < 0 && diractionRight == true)
        {
            Flip();
        }
        else if (horizontalMove > 0 && !diractionRight)
        {
            Flip();
        }

        //float verticalMove = Input.GetAxis("Vertical");
        //anim.SetFloat("vertical", verticalMove);
    }
    void Flip()
    {
        diractionRight = !diractionRight;
        Vector3 heroScale = gameObject.transform.localScale;
        heroScale.x *= -1;
        gameObject.transform.localScale = heroScale;
        
    }
    public void RestartHero()
    {
        gameObject.transform.position = startPoint.position;
    }

}
