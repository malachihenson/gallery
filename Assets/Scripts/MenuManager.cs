using System.Collections;
using System.IO;
using UnityEngine;
using TMPro;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject[] welcomeScreens;
    [SerializeField] private TMP_InputField[] welcomeInputs;
    [SerializeField] private TextMeshProUGUI[] welcomeResponses;
    [SerializeField] private GameObject[] indexScreens;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject globalFade;
    private SaveObject currentSave = new SaveObject();
    private string settingsPath;
    void Start()
    {
        settingsPath = Application.persistentDataPath + "/currentSave.save";
        if(File.Exists(settingsPath))
        {
            currentSave = JsonUtility.FromJson<SaveObject>(File.ReadAllText(settingsPath));
            StartCoroutine(Transition(0));
            SyncSettings();
        } else
        {
            StartCoroutine(Transition(1));
        }
    }
    void Update()
    {
        
    }
    public void BeginTour()
    {
        
    }
    public void OpenSettings()
    {
        
    }
    public void ExitGame()
    {
        
    }
    private void SyncSettings()
    {
        currentSave = JsonUtility.FromJson<SaveObject>(File.ReadAllText(settingsPath));
        //eventually update stuff from here
    }
    public void SubmitButton(int id)
    {
        switch(id)
        {
            case 0:
                StartCoroutine(Transition(2));
                break;
            case 1:
                if(welcomeInputs[0].text.Length > 0)
                {
                    StartCoroutine(Transition(3));
                }
                break;
            case 2:
                StartCoroutine(Transition(4));
                break;
            case 3:
                //jazz music
                StartCoroutine(Transition(5));
                break;
            case 4:
                //classical music
                StartCoroutine(Transition(5));
                break;
            case 5:
                //rich
                welcomeResponses[0].text = "Splendid.";
                StartCoroutine(Transition(6));
                break;
            case 6:
                //poor
                welcomeResponses[0].text = "This experience is only for those with a highly sophisticated palate. May I suggest the local playground instead for someone like you?";
                StartCoroutine(Transition(6));
                break;
            case 7:
                StartCoroutine(Transition(7));
                break;
            case 8:
                //sensitive files
                welcomeResponses[1].text = "Even better.";
                StartCoroutine(Transition(8));
                break;
            case 9:
                //no sensitive files
                welcomeResponses[1].text = "Rather disappointing.";
                StartCoroutine(Transition(8));
                break;
            case 10:
                StartCoroutine(Transition(9));
                break;
            case 11:
                //yes jumpscares
                StartCoroutine(Transition(10));
                break;
            case 12:
                //no jumpscares
                StartCoroutine(Transition(10));
                break;
            case 13:
                StartCoroutine(Transition(11));
                break;
            case 14:
                StartCoroutine(Transition(12));
                break;
        }
    }
    IEnumerator Transition(int id)
    {
        globalFade.SetActive(true);
        globalFade.GetComponent<Animator>().ResetTrigger("Fade");
        globalFade.GetComponent<Animator>().SetTrigger("Fade");
        yield return new WaitForSeconds(0.75f);
        switch(id)
        {
            case 0:
                mainMenu.SetActive(true);
                break;
            case 1:
                welcomeScreens[0].SetActive(true);
                break;
            case 2:
                welcomeScreens[0].SetActive(false);
                welcomeScreens[1].SetActive(true);
                break;
            case 3:
                welcomeScreens[1].SetActive(false);
                welcomeScreens[2].SetActive(true);
                //store player name
                break;
            case 4:
                welcomeScreens[2].SetActive(false);
                welcomeScreens[3].SetActive(true);
                break;
            case 5:
                welcomeScreens[3].SetActive(false);
                welcomeScreens[4].SetActive(true);
                break;
            case 6:
                welcomeScreens[4].SetActive(false);
                welcomeScreens[5].SetActive(true);
                break;
            case 7:
                welcomeScreens[5].SetActive(false);
                welcomeScreens[6].SetActive(true);
                break;
            case 8:
                welcomeScreens[6].SetActive(false);
                welcomeScreens[7].SetActive(true);
                break;
            case 9:
                welcomeScreens[7].SetActive(false);
                welcomeScreens[8].SetActive(true);
                break;
            case 10:
                welcomeScreens[8].SetActive(false);
                welcomeScreens[9].SetActive(true);
                break;
            case 11:
                welcomeScreens[9].SetActive(false);
                welcomeScreens[10].SetActive(true);
                break;
            case 12:
                welcomeScreens[10].SetActive(false);
                mainMenu.SetActive(true);
                break;
        }
        yield return new WaitForSeconds(0.75f);
        globalFade.SetActive(false);
    }
    public class SaveObject
    {
        public string playerName;
        public int musicPreference;
        public bool rich;
        public bool sensitiveFiles;
        public bool jumpscares;
    }
}
