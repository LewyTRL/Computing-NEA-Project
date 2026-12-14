using UnityEngine;

public class UniversalgameplayController : MonoBehaviour
{
    private UIManager uimanager;

    public float timeremaining = 11;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        uimanager = GameObject.Find("Canvas").GetComponent<UIManager>();
  
    }

    // Update is called once per frame
    void Update()
    {
        if (timeremaining > 0)
        {
            timeremaining -= Time.deltaTime;
            uimanager.Updatetimer((int)timeremaining);
        }
        if (timeremaining <= 0)
        {
            timeremaining = 11;
        }
    }
}
