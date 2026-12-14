using Unity.Hierarchy;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class UniversalgameplayController : MonoBehaviour
{
    private UIManager uimanager;

   [SerializeField] private GameObject food;
    
    private Controller player;

    public int roundnumber = 1;

    public float daytimelength = 10;
    public float timeremaining;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        uimanager = GameObject.Find("Canvas").GetComponent<UIManager>();
        timeremaining = daytimelength;
        player = GameObject.Find("Creature1").GetComponent<Controller>();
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
            timeremaining = daytimelength;
            spawnfood(roundnumber);
            roundnumber += 1;
            player.score = 0;
            uimanager.Updatescore(player.score);
        }
    }

    void spawnfood(int roundnumber)
    {
        for (int i = 1; i <= roundnumber; i++)
        {
            Object.Instantiate(food, new Vector3(Random.Range(15.0f, -15.0f), Random.Range(4.0f, -4.0f)), Quaternion.identity);
        }
    }
}
