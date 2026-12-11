using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Threading.Tasks;
using System.Collections;


public class ArtManager : MonoBehaviour
{
    [SerializeField] private PlayerInput pi;
    [SerializeField] private GameObject artwork;
    [SerializeField] private DialogManager dm;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip[] classicalMusic;
    [SerializeField] private TextMeshProUGUI nameText;
    public List<string> allImagePaths = new List<string>();
    private InputAction moveAction;
    public Vector2 moveValue;
    private SaveObject currentSave;
    private string savePath;
    private int numPictures;
    private Texture2D currentTexture;
    private Sprite currentSprite;
    private Rect spriteRect;
    private Vector3 spritePos;
    public float pos;
    public int pictureNum;
    private int permNum;
    public bool movementEnabled;
    private int currentSong;
    void Start()
    {
        pi.actions.FindActionMap("UI").Disable();
        moveAction = InputSystem.actions.FindAction("Move");
        savePath = Application.persistentDataPath + "/currentSave.save";
        currentSave = JsonUtility.FromJson<SaveObject>(File.ReadAllText(savePath));
        numPictures = currentSave.galleryImageNum;
        allImagePaths = currentSave.filePaths;
        dm.playerName = currentSave.playerName;
        while(allImagePaths.Count > numPictures)
        {
            allImagePaths.RemoveAt(allImagePaths.Count - 1);
        }
        int n = allImagePaths.Count;
        while(n > 1)
        {
            n--;
            int k = UnityEngine.Random.Range(0, n + 1);
            string value = allImagePaths[k];
            allImagePaths[k] = allImagePaths[n];
            allImagePaths[n] = value;
        }
        pictureNum = 0;
        permNum = 0;
        SpawnPicture(0, false);
        dm.DialogLine(0);
        musicSource.volume = currentSave.musicVolume * currentSave.masterVolume * 0.4f;
        StartCoroutine(PlayMusic());
        nameText.text = currentSave.playerName + "'s Gallery";
    }
    void Update()
    {
        if(movementEnabled)
        {
            moveValue = moveAction.ReadValue<Vector2>();
        } else
        {
            moveValue = Vector3.zero;
        }
        if(pos < 0 && moveValue.x < 0)
        {
            moveValue.x = 0;
        }
        pos += moveValue.x * 5 * Time.deltaTime;
        if(pos >= ((pictureNum + 1) * 20))
        {
            pictureNum++;
            SpawnPicture(pictureNum, false);
        }
        if(pos >= ((pictureNum + 1) * 20) - 10)
        {
            if(permNum == pictureNum)
            {
                permNum++;
                Analyze();
            }
        }
        if(pos <= (pictureNum - 1) * 20)
        {
            pictureNum--;
            SpawnPicture(pictureNum, true);
        }
    }
    private void Analyze()
    {
        int commentType = UnityEngine.Random.Range(0, 3);
        if(permNum == 1)
        {
            commentType = 0;
        }
        if(commentType == 0)
        {
            dm.DialogLine(UnityEngine.Random.Range(4, 76));
        }
    }
    private async void SpawnPicture(int id, bool negative)
    {
        currentTexture = null;
        currentSprite = null;
        string path = allImagePaths[id];
        byte[] fileData = await Task.Run(() =>
            File.ReadAllBytes(path)
        );
        currentTexture = new Texture2D(2,2);
        currentTexture.LoadImage(fileData);
        currentTexture = ResizeTexture(currentTexture, 500);
        spriteRect = new Rect(0.0f, 0.0f, currentTexture.width, currentTexture.height);
        currentSprite = Sprite.Create(currentTexture, spriteRect, new Vector2(0.5f, 0));
        if(negative)
        {
            spritePos = new Vector3(-20, -1.5f, -1);
        } else
        {
            spritePos = new Vector3(20, -1.5f, -1);
        }
        GameObject newPicture = Instantiate(artwork, spritePos, transform.rotation);
        newPicture.GetComponent<SpriteRenderer>().sprite = currentSprite;
        newPicture.transform.GetChild(0).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "\"" + Path.GetFileName(allImagePaths[id]) + "\"";
        newPicture.GetComponent<ArtController>().am = gameObject.GetComponent<ArtManager>();
        newPicture.GetComponent<ArtController>().destroyObj = true;
    }
    private Texture2D ResizeTexture(Texture2D source, int maxHeight)
    {
        if(source.height <= maxHeight) return source;
        float scale = (float)maxHeight / source.height;
        int newWidth = Mathf.RoundToInt(source.width * scale);
        RenderTexture rt = RenderTexture.GetTemporary(newWidth, maxHeight, 0);
        RenderTexture previous = RenderTexture.active;
        //this is a cool thing I didn't know about before!
        Graphics.Blit(source, rt);
        RenderTexture.active = rt;
        Texture2D resized = new Texture2D(newWidth, maxHeight, TextureFormat.RGBA32, false);
        resized.ReadPixels(new Rect(0, 0, newWidth, maxHeight), 0, 0);
        resized.Apply();
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(rt);
        Destroy(source);
        return resized;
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
