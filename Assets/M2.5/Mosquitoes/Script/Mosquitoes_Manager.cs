using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class Mosquitoes_Manager : MonoBehaviour
{
    public Transform Mosquitoe_Prefab;
    public int MaxMosquitoes;
    public Breeding_Site[] Breeding_Sites;
    public float Spawn_Cooldown;
    public List<Transform> Mosquitoes;
    public float Mosquitoe_lifespan;
    private void Start()
    {
        InvokeRepeating("Spawn",0,Spawn_Cooldown);
    }
    public void Spawn()
    {
        if (Mosquitoes.Count < MaxMosquitoes)
        {
            foreach(Breeding_Site B in Breeding_Sites)
            {
                if (B.IsActive)
                {
                    Transform mos = Instantiate(Mosquitoe_Prefab, B.transform.position, Quaternion.identity);
                    Mosquitoe M = mos.GetComponent<Mosquitoe>();
                    M.StartCoroutine(M.Lifespan(Mosquitoe_lifespan));
                    M.MosManager = this;
                    Mosquitoes.Add(mos);
                    
                }
            }
            
        }
    }
}
