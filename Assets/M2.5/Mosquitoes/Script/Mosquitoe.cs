using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class Mosquitoe : MonoBehaviour
{
    public NavMeshAgent agent;

    public bool Is_Infectious;

    public bool Ready_to_Bite;
    public float Bite_Cooldown;
    public Villager Bite_Target;
    public Mosquitoes_Manager MosManager;
    public float Incubating_Infection_Delay;
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        StartCoroutine(Roaming());
        Invoke("Cooldown_Bite", Bite_Cooldown);
    }
    public IEnumerator Lifespan(float L)
    {
        yield return new WaitForSeconds(L);
        MosManager.Mosquitoes.Remove(transform);
        Destroy(gameObject);
    }
    public IEnumerator Roaming()
    {
        Vector3 tarpos = transform.position;
        tarpos.x += Random.Range(-15, 15);
        tarpos.z += Random.Range(-15, 15);
        agent.SetDestination(tarpos);
        yield return new WaitUntil(() => agent.remainingDistance < 0.25f);
        StartCoroutine(Roaming());
    }
    public IEnumerator Bite(Villager target)
    {
        StopCoroutine(Roaming());
        agent.SetDestination(target.transform.position);
        yield return new WaitUntil(() => agent.remainingDistance < 0.25f);

        if(!Is_Infectious)
        {
            if (target.Infection_State == Villager.infection_state.Infected)
            {
                Invoke("Incubating_Infection", Incubating_Infection_Delay);
            }
        }
        else
        {
            if (target.Infection_State != Villager.infection_state.Infected)
            {
                target.Infection_State = Villager.infection_state.Infected;
            }
        }
        Ready_to_Bite = false;
        Invoke("Cooldown_Bite",Bite_Cooldown);
        StartCoroutine(Roaming());
    }
    public void Cooldown_Bite()
    {
        Bite_Target = null;
        Ready_to_Bite = true;
    }
    public void Incubating_Infection()
    {
        Is_Infectious = true;
        //////////Temp////////////
        GetComponent<Renderer>().material.color = Color.red;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (Ready_to_Bite && other.gameObject.GetComponent<Villager>().Infection_State != Villager.infection_state.Recovering)
        {
            if (Bite_Target == null)
            {
                Bite_Target = other.gameObject.GetComponent <Villager>();
            }
            StartCoroutine(Bite(Bite_Target));
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.GetComponent<Villager>() == Bite_Target)
        {
            Bite_Target = null;
        }
    }
}
