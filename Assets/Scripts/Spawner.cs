using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    public GameObject Object; //what object to instantiate

    public Vector2 spawnPos; //where it will spawn

    public List<Transform> positions = new List<Transform> (); //list of spawn locations

    public int which;

    [SerializeField] private bool reroll = false; //for debugging to check if spawning works correctly

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print(positions.Count); //debugging purposes
        Spawn();
    }

    // Update is called once per frame
    void Update()
    {
        if (reroll) //if the player presses the reroll, it runs the spawning again. Its basically a button in the inspector. For debugging
        {
            reroll = false;           
            Spawn();                 
        }       

    }

    void Randomise()
    {        
        which = Random.Range(1, positions.Count + 1); //randomises which position will get picked from a scale of 1 to how long the list is.
    }                                                 // +1 because the max range is excluded in the randomiser function

    public void Spawn()
    {
        Randomise();    //runs the randomiser first 

        for(int i = 1; i <= positions.Count; i++) //checks every position in the list to check if the position and which number the randomiser picked matches
        {
            print("the value i is " +  i);
            if (i == which)
            {
                spawnPos = positions[i - 1].position; //if it matches, it sets the spawnposition to that object in the list's position
            }
        }

        Instantiate(Object, spawnPos, Quaternion.identity); //then it spawns the object in the chosen location

        print("Object spawned"); //debugging purposes
    }

}
