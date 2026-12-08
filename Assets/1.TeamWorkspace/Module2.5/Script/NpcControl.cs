using TMPro;
using UnityEngine;

public class NpcControl : MonoBehaviour
{
    public GameObject ui;
    public TextMeshProUGUI[] textMeshProUGUIs;
    public Transform hospital;
    int temperature;
    int vomitperday;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ui.SetActive(false);
        RandomSyp();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void RandomSyp()
    {
        RandomTemp();
        RandomVomit();
        updateUI();
    }

    void RandomTemp()
    {
        temperature = Random.Range(30, 50);
    }

    void RandomVomit()
    {
        vomitperday = Random.Range(1, 10);
    }

    void updateUI()
    {
        textMeshProUGUIs[0].text = ">Temperature: " + temperature.ToString() + "°c";
        textMeshProUGUIs[1].text = ">Vomit " + vomitperday.ToString() + " per day";
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "MainCamera")
        {
            ui.SetActive(true);
        }
    }

    public void MoveToHospital()
    {
        transform.position = hospital.position;
    }
}
