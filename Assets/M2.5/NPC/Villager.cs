using System.Collections;
using UnityEngine;

public class Villager : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(Infected());
    }
    public IEnumerator Infected()
    {
        yield return new WaitUntil(() => Infection_State == infection_state.Infected);
        GetComponent<Renderer>().material.color = Color.red;
    }
    public enum infection_state
    {
        Not_Infected,
        Infected,
        Recovering
    }
    public infection_state Infection_State;
}
