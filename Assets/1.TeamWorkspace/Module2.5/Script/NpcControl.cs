using TMPro;
using UnityEngine;

public class NpcControl : MonoBehaviour
{
    public GameObject ui;
    public TextMeshProUGUI[] textMeshProUGUIs;
    public Transform hospital;
    public float rotateSpeed;
    int temperature;
    int vomitperday;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ui.SetActive(false);
        RandomSyp();
    }
    
    void RandomSyp()
    {
        RandomTemp();
        RandomVomit();
        updateUI();
    }

    void RandomTemp()
    {
        temperature = Random.Range(30, 45);
    }

    void RandomVomit()
    {
        vomitperday = Random.Range(0, 6);
    }

    void updateUI()
    {
        textMeshProUGUIs[0].text = ">Temperature: " + temperature.ToString() + "°c";
        textMeshProUGUIs[1].text = ">Vomit " + vomitperday.ToString() + " per day";
    }
    public void MoveToHospital()
    {
        transform.position = hospital.position;
    }

    public void StayHomeButton()
    {

    }

    void RotateToPlayer(Transform playerPos)
    {
       Vector3 pos = playerPos.position - transform.position;
        pos.y = 0;

        Quaternion targetRotation = Quaternion.LookRotation(pos);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed*Time.deltaTime);
    }

    private void OnTriggerStay(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            ui.SetActive(true);
            RotateToPlayer(other.transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            ui.SetActive(false); 
        }
    }

}
