using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject[] welcomeScreens;
    [SerializeField] private TMP_InputField[] welcomeInputs;
    [SerializeField] private TextMeshProUGUI[] welcomeResponses;
    [SerializeField] private GameObject[] indexScreens;
    [SerializeField] private TextMeshProUGUI createInfo;
    [SerializeField] private TextMeshProUGUI numberHeader;
    [SerializeField] private TMP_InputField usingCount;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject globalFade;
    [SerializeField] private GameObject settingsObject;
    [SerializeField] private FileManager fm;
    [SerializeField] private SettingsManager sm;
    public AudioSource musicSource;
    public AudioSource sfxSource;
    [SerializeField] private AudioClip[] classicalMusic;
    [SerializeField] private AudioClip[] soundEffects;
    public SaveObject currentSave = new SaveObject();
    public bool skipInit;
    private string settingsPath;
    private int currentSong = -1;
    void Start()
    {
        settingsPath = Application.persistentDataPath + "/currentSave.save";
        if(File.Exists(settingsPath) || skipInit)
        {
            currentSave = JsonUtility.FromJson<SaveObject>(File.ReadAllText(settingsPath));
            StartCoroutine(Transition(0));
            SyncSettings();
        } else
        {
            CreateNewFile();
            StartCoroutine(Transition(1));
        }
    }
    void Update()
    {
        
    }
    public void BeginTour()
    {
        if(!fm.indexedFiles)
        {
            StartCoroutine(Transition(13));
        } else
        {
            CreateGallery(false);
        }
    }
    public void OpenSettings()
    {
        StartCoroutine(Transition(17));
    }
    public void ExitGame()
    {
        Application.Quit();
    }
    public void CreateGallery(bool save)
    {
        createInfo.text = "Our team was able to assemble a collection of " + fm.numImages.ToString("N0") + " available works to display.";
        numberHeader.text = "Number of works to use (Max. " + fm.numImages.ToString("N0") + ")";
        currentSave.indexedFiles = fm.indexedFiles;
        currentSave.galleryImageNum = fm.numImages;
        currentSave.filePaths = fm.allImages;
        if(save)
        {
            SaveSettings();
        }
        StartCoroutine(Transition(15));
    }
    private void CreateNewFile()
    {
        currentSave.playerName = "";
        currentSave.rich = false;
        currentSave.sensitiveFiles = false;
        currentSave.jumpscares = false;
        currentSave.indexedFiles = false;
        currentSave.galleryImageNum = 0;
        currentSave.filePaths = new List<string>();
        currentSave.fullScreen = true;
        currentSave.vSync = true;
        currentSave.masterVolume = 1;
        currentSave.musicVolume = 1;
        currentSave.sfxVolume = 1;
        SyncSettings();
        SaveSettings();
    }
    private void SyncSettings()
    {
        //eventually update the rest of the stuff from here
        fm.indexedFiles = currentSave.indexedFiles;
        fm.allImages = currentSave.filePaths;
        fm.numImages = currentSave.filePaths.Count;
    }
    public void SaveSettings()
    {
        string json = JsonUtility.ToJson(currentSave);
        File.WriteAllText(settingsPath, json);
    }
    public void SubmitButton(int id)
    {
        sfxSource.clip = soundEffects[0];
        sfxSource.Play();
        switch(id)
        {
            case 0:
                StartCoroutine(Transition(2));
                break;
            case 1:
                if(welcomeInputs[0].text.Length > 0)
                {
                    currentSave.playerName = welcomeInputs[0].text;
                    StartCoroutine(Transition(3));
                }
                break;
            case 2:
                StartCoroutine(Transition(4));
                break;
            case 5:
                currentSave.rich = true;
                welcomeResponses[0].text = "Splendid.";
                StartCoroutine(Transition(6));
                break;
            case 6:
                currentSave.rich = false;
                welcomeResponses[0].text = "This experience is only for those with a highly sophisticated palate. May I suggest the local playground instead for someone like you?";
                StartCoroutine(Transition(6));
                break;
            case 7:
                StartCoroutine(Transition(7));
                break;
            case 8:
                currentSave.sensitiveFiles = true;
                welcomeResponses[1].text = "Even better.";
                StartCoroutine(Transition(8));
                break;
            case 9:
                currentSave.sensitiveFiles = false;
                welcomeResponses[1].text = "Rather disappointing.";
                StartCoroutine(Transition(8));
                break;
            case 10:
                StartCoroutine(Transition(9));
                break;
            case 11:
                currentSave.jumpscares = true;
                StartCoroutine(Transition(10));
                break;
            case 12:
                currentSave.jumpscares = false;
                StartCoroutine(Transition(10));
                break;
            case 13:
                StartCoroutine(Transition(11));
                break;
            case 14:
                SaveSettings();
                StartCoroutine(Transition(12));
                break;
            case 15:
                StartCoroutine(Transition(14));
                break;
            case 16:
                if(int.Parse(usingCount.text) > 0)
                {
                    currentSave.galleryImageNum = int.Parse(usingCount.text);
                    StartCoroutine(Transition(16));
                }
                break;
        }
    }
    public IEnumerator Transition(int id)
    {
        globalFade.SetActive(true);
        globalFade.GetComponent<Animator>().ResetTrigger("Fade");
        globalFade.GetComponent<Animator>().SetTrigger("Fade");
        yield return new WaitForSeconds(0.75f);
        switch(id)
        {
            case 0:
                mainMenu.SetActive(true);
                StartCoroutine(PlayMusic());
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
                StartCoroutine(PlayMusic());
                break;
            case 13:
                mainMenu.SetActive(false);
                indexScreens[0].SetActive(true);
                break;
            case 14:
                indexScreens[0].SetActive(false);
                indexScreens[1].SetActive(true);
                break;
            case 15:
                mainMenu.SetActive(false);
                indexScreens[1].SetActive(false);
                indexScreens[2].SetActive(true);
                break;
            case 16:
                indexScreens[2].SetActive(false);
                SceneManager.LoadScene("MainGame");
                break;
            case 17:
                mainMenu.SetActive(false);
                sm.OpenSettings();
                break;
            case 18:
                settingsObject.SetActive(false);
                mainMenu.SetActive(true);
                break;
        }
        yield return new WaitForSeconds(0.75f);
        globalFade.SetActive(false);
        if(id==14)
        {
            fm.IndexFiles();
        }
    }
    IEnumerator PlayMusic()
    {
        currentSong = UnityEngine.Random.Range(0, classicalMusic.Length);
        musicSource.clip = classicalMusic[currentSong];
        musicSource.Play();
        yield return new WaitForSeconds(classicalMusic[currentSong].length + 3.0f);
        StartCoroutine(PlayMusic());
    }
    [System.Serializable]
    public class SaveObject
    {
        public string playerName;
        public bool rich;
        public bool sensitiveFiles;
        public bool jumpscares;
        public bool indexedFiles;
        public int galleryImageNum;
        public List<string> filePaths;
        public bool fullScreen;
        public bool vSync;
        public float masterVolume;
        public float musicVolume;
        public float sfxVolume;
    }
}
