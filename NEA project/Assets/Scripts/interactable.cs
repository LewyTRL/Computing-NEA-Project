using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Food : MonoBehaviour
{

    public Controller player;
    public UniversalgameplayController gamecontroller;
    

    public bool held;

    private bool interactcheck;
    private float toucherradius = 0.2f;

    public Transform Toucher;
    public LayerMask DefaultLayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        held = false;


    }

    // Update is called once per frame
    void Update()
    {

        if (interactcheck)
        {
            player.nearestobject = this.gameObject;
        }

        if (held)
        {
            transform.position = new Vector3(player.transform.position.x, player.transform.position.y + 0.6f);
        }

        if (gamecontroller.timeremaining <= 1)
        {
            cycle();
        }

    }

    public void pickup()
    {
        held = true;
    }

    public void dropped()
    {
        held = false;
    }

   

   //interact is called upon object interaction
    public void consume()
    {
        //subroutine will be called when the object needs to be removed
        Object.Destroy(this.gameObject);
    }

    void FixedUpdate()
    {
        interactcheck = Physics2D.OverlapCircle(Toucher.position, 5 * toucherradius, DefaultLayer);
        

    }

    public void create()
    {
        //subroutine will be called when the object needs to be created
        Object.Instantiate(this.gameObject, new Vector3(Random.Range(-5.0f, 5.0f), Random.Range(-5.0f, 5.0f)), Quaternion.identity);
    }

    public void cycle()
    {
        create();
        Object.Destroy(this.gameObject);
    }
}

