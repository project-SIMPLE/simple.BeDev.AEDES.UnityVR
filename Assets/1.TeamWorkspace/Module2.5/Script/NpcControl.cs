using TMPro;
using UnityEngine;

public class NpcControl : MonoBehaviour
{
    [Header("Reffecrent")]
    public Transform housePos;

    public GameObject ui;
    public TextMeshProUGUI[] textMeshProUGUIs;
    public Transform hospital;
    public float rotateSpeed;

    int temperature;
    int vomitperday;
    bool bited;
    bool hasHeadache;
    bool hasEyeStrain;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ui.SetActive(false);
        RandomSyp();
    }

    #region Sypo
    void RandomSyp()
    {
        RandomTemp();
        RandomVomit();
        RandomHeadec();
        updateUI();
    }

    void RandomTemp()
    {
        temperature = Random.Range(30, 45);
    }

    void RandomVomit()
    {
        if (bited)
        {
            vomitperday = Random.Range(0, 6);
        } else
        {
            updateUI();
        }
        
    }

    void RandomHeadec()
    {
        int persent = 30;
        int ran;

        ran = Random.Range(0, 100);

        if (bited)
        {
            persent = 70;

            if (ran >= persent)
            {
                hasHeadache = true;
            }
        }
        else
        {
            if (ran >= persent)
            {
                hasHeadache = true;
            }
        }

        updateUI();
    }

    void RandomEyeStrain()
    {

    }
    #endregion

    void updateUI()
    {
        textMeshProUGUIs[0].text = ">Temperature: " + temperature.ToString() + "°c";
        textMeshProUGUIs[1].text = ">Vomit " + vomitperday.ToString() + " per day";

        if (hasHeadache)
        {
            textMeshProUGUIs[2].text = ">Has Headache";
        } else { textMeshProUGUIs[2].text = ">Not has Headache"; }

        if (hasEyeStrain)
        {
            textMeshProUGUIs[3].text = ">Has EyeStrain";
        } else { textMeshProUGUIs[3].text = ">Not has EyeStrain"; }
    }
    public void MoveToHospital()
    {
        transform.position = hospital.position;
    }

    public void StayHomeButton()
    {
        transform.position = housePos.position;
        this.gameObject.SetActive(false);
    }

    void RotateToPlayer(Transform playerPos)
    {
       Vector3 pos = playerPos.position - transform.position;
        pos.y = 0;

        Quaternion targetRotation = Quaternion.LookRotation(pos);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed*Time.deltaTime);
    }

    public void CkeckingSlicknese()
    {
        if (temperature >= 38 && vomitperday >= 4 && hasHeadache && hasEyeStrain)
        {
            MoveToHospital();
        }
        else { StayHomeButton(); }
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
