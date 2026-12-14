using System;
using System.Data;
using System.Drawing;
using TMPro;
using UnityEngine;
using WebSocketSharp;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int score;
    public int LayEggScore, MatingScore,DrinkBloodScore,DrinkNectarScore;
    public int time,Maxtime;
    public TextMeshProUGUI ScoreUI, LayEggUI, MatingUI, DrinkBloodUI, DrinkNectarUI;
    public TextMeshProUGUI scoretext,TimeUI,DeathText;
    public GameObject DangerUI,DeathUI,TimeOutUI,questUI;
    public GameObject Rain;
    public PlayerMain player;
    public GameObject[] Human;
    public WaterContainer[] waterContainers;
    public bool IsRain;
    /// <summary>True once the whole clutch is laid: the run is won and ends there (see <see cref="Victory"/>).</summary>
    public bool Won;
    private void Awake()
    {
        instance = this;
        waterContainers = FindObjectsOfType<WaterContainer>();
        // The in-headset HUD (Module 2 style) is built from code; it hides and mirrors the scene's PlayerUI.
        if (GetComponent<Module1HUD>() == null) gameObject.AddComponent<Module1HUD>();
        // Ambience, creatures and feedback sounds are added from code too (clips in Resources/Module1/Module1SoundBank).
        if (GetComponent<Module1Sounds>() == null) gameObject.AddComponent<Module1Sounds>();
    }

    private void Start()
    {
        if (SaveManager.instance != null)
        {
            score = SaveManager.instance.a.Score;
            LayEggScore = SaveManager.instance.a.LayEggScore;
            MatingScore = SaveManager.instance.a.MatingScore;
            DrinkNectarScore = SaveManager.instance.a.DrinkNectarScore;
            DrinkBloodScore = SaveManager.instance.a.DrinkBloodScore;
            scoretext.text = "Score: " + score.ToString();
            time = SaveManager.instance.a.time;
        }
        else
        {
            time = 300;
        }
        Maxtime = time;
        CancelInvoke("Settime");
        InvokeRepeating("Settime", 0, 1);
    }
    private void Update()
    {
        questUI.SetActive(player.L_gripValue);
    }
    /// <summary>
    /// How long the time-out score card stays up before the run goes back to the module menu on its
    /// own. A button press before then still goes to Module 1's start screen (see PlayerMain).
    /// </summary>
    const float ReturnToMenuDelay = 5f;

    void ReturnToMenu() => AppFlow.ReturnToMenu();

    public void Settime()
    {
        time -= 1;
        if(SaveManager.instance!= null)
        {
            SaveManager.instance.a.time = time;
            SaveManager.SavePlayerData(SaveManager.instance.a);
        }
        if (time % 60 <= 9)
        {
            TimeUI.text = (time / 60).ToString() + ":0" + (time % 60).ToString();
        }
        if (time % 60>9)
        {
            TimeUI.text = (time / 60).ToString() + ":" + (time % 60).ToString();
        }
        if (time <= 0)
        {
            TimeOut();
            CancelInvoke("Settime");
            Invoke(nameof(ReturnToMenu), ReturnToMenuDelay);
        }
        if(time<Maxtime*0.66f&&time>Maxtime*0.33f)
        {
            IsRain = true;
            Rain.SetActive(true);
        }
        if (time < Maxtime * 0.33f)
        {
            IsRain = false;
            Rain.SetActive(false);
        }
    }
    public void setscore(int sc)
    {
        score += sc;
        scoretext.text = "Score: "+ score.ToString();
        if (SaveManager.instance != null){
            if(SaveManager.instance.a!=null)
            {
                SaveManager.instance.a.Score = score;
                SaveManager.instance.a.LayEggScore = LayEggScore;
                SaveManager.instance.a.MatingScore = MatingScore;
                SaveManager.instance.a.DrinkNectarScore = DrinkNectarScore;
                SaveManager.instance.a.DrinkBloodScore = DrinkBloodScore;
            }
            else
            {

            }
            SaveManager.SavePlayerData(SaveManager.instance.a);
        }
    }
    public void GameOver(string DeathMessage)
    {
        player.Death = true;
        DeathUI.SetActive(true);
        //CancelInvoke("Settime");
        Invoke("RestartAble",1);
        DeathText.text = DeathMessage;
    }
    public void TimeOut()
    {
        TimeOutUI.SetActive(true);
        ScoreUI.text = score.ToString();
        LayEggUI.text = LayEggScore.ToString();
        MatingUI.text = MatingScore.ToString();
        DrinkBloodUI.text = DrinkBloodScore.ToString();
        DrinkNectarUI.text = DrinkNectarScore.ToString();
        Invoke("RestartAble", 1);
    }

    /// <summary>
    /// The player completed the life cycle and laid the full clutch. Called by QuestSystem when the
    /// egg quest latches, so the run ends there instead of leaving the player to fly around until the
    /// clock runs out. Shows the time-out score card (Module1HUD swaps in a win title) and, like a
    /// time-out, the next button press goes back to the start menu rather than into a new life.
    /// </summary>
    public void Victory()
    {
        if (Won || player.Death || player.RestartAble) return;
        Won = true;
        CancelInvoke("Settime");
        if (SaveManager.instance != null && SaveManager.instance.a != null)
        {
            // PlayerMain's restart sends a saved time of 0 to the menu.
            SaveManager.instance.a.time = 0;
            SaveManager.SavePlayerData(SaveManager.instance.a);
        }
        TimeOut();
    }
    public void RestartAble()
    {
        player.RestartAble = true;
    }
}
