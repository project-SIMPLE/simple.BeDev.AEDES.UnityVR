using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class HouseNPC : MonoBehaviour
{
    public GameObject[] objectives;
    public NpcControl npcOwner;
    public GameObject doorObject;

    Animator doorAnim;
    bool stayed, quest;

    private void Update()
    {
        GenerateObjectives();

        if(!quest)
        {
            
        }
    }

    public void GenerateObjectives()
    {
        if(stayed)
        {
            foreach (GameObject obj in objectives)
            {
                obj.SetActive(true);
            }
        }
    }
}
