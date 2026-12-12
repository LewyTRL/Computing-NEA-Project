using System.Numerics;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using static System.Runtime.CompilerServices.RuntimeHelpers;

public class Controller : MonoBehaviour
{
    public float movespeed = 5.0f;
    public float jumpforce = 10.0f;
    public Transform groundcheck;
    public float groundcheckradius = 0.2f;


   
    public LayerMask groundlayer;
    public LayerMask interactableLayer;


    private UIManager uimanager;
    private int score;

    private Rigidbody2D rb;
    private bool isgrounded;
    public bool isholding;
    private bool interactproxycheck;

    public GameObject nearestobject;
    

    private Food heldobject; 
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        score = 0;
        uimanager = GameObject.Find("Canvas").GetComponent<UIManager>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveinput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new UnityEngine.Vector2(moveinput * movespeed, rb.linearVelocity.y);

        if (Input.GetKeyDown("space") && isgrounded)
        {
            rb.linearVelocity = new UnityEngine.Vector2(rb.linearVelocity.x, jumpforce);

        }

        if (Input.GetKeyDown("s"))
        {
            rb.linearVelocity = new UnityEngine.Vector2(rb.linearVelocity.x, -jumpforce);
        }

        if (Input.GetKeyDown("q") && interactproxycheck)
        {
            if (isholding == true)
            {
                isholding = false;
                heldobject.dropped();
                heldobject = null;

                if (isgrounded == false)
                {
                    rb.linearVelocity = new UnityEngine.Vector2(rb.linearVelocity.x, 0.5f*jumpforce);
                }
            }
            else if (isholding == false)
            { 
                    isholding = true;
                heldobject = nearestobject.GetComponent<Food>();
                heldobject.pickup();
            }
            
        }
        if (Input.GetKeyDown("e") && isholding)
        {
            addscore(1);
            heldobject.create();
            heldobject.consume();

            isholding = false;
           

        }


    }

    private void FixedUpdate()
    {
        isgrounded = Physics2D.OverlapCircle(groundcheck.position, groundcheckradius, groundlayer);

        interactproxycheck = Physics2D.OverlapCircle(groundcheck.position, 5*groundcheckradius, interactableLayer);
    }




    public void addscore(int points)
    {
        score += points;
        uimanager.Updatescore(score);
    }
}
