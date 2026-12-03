using UnityEngine;

public class GameManager : MonoBehaviour
{
    //To do (in list of importance): enemy procedural spawn (for loop), track hazards (array), all LVL8 High score game stuff
    //Godspeed solider o7

    //Stuff for just the hazards/targets
    [SerializeField] GameObject[] hazardsArray; //my hazards array
    public Transform[] targets;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 10; i++) //spawning in random hazards assigned to a random target
        {
            Vector3 newPosition = Vector3.zero;
            newPosition.x = Random.Range(-9, 9);
            newPosition.y = Random.Range(-5, 5);

            int randomHazard = Random.Range(0, hazardsArray.Length); //holy shit I got the array to work -> my brain was broken... this just randomizes which hazard is gonna spawn

            GameObject newHazards = Instantiate(hazardsArray[randomHazard], newPosition, Quaternion.identity);

            int randomNum = Random.Range(0, targets.Length); //using targets.Length so I don't have to give hard numbers if I increase the size

            newHazards.GetComponent<HazardControl>().moveToObj = targets[randomNum];
        }
    }
}
