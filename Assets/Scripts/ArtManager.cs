using System.Collections.Generic;
using System.IO;
using System.Drawing;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;


public class ArtManager : MonoBehaviour
{
    [SerializeField] private PlayerInput pi;
    [SerializeField] private GameObject artwork;
    private List<string> allImagePaths = new List<string>();
    private InputAction moveAction;
    public Vector2 moveValue;
    private SaveObject currentSave;
    private string savePath;
    private int numPictures;
    private Texture2D currentTexture;
    private Sprite currentSprite;
    private Rect spriteRect;
    public float pos;
    void Start()
    {
        QualitySettings.vSyncCount = 2;
        pi.actions.FindActionMap("UI").Disable();
        moveAction = InputSystem.actions.FindAction("Move");
        savePath = Application.persistentDataPath + "/currentSave.save";
        currentSave = JsonUtility.FromJson<SaveObject>(File.ReadAllText(savePath));
        numPictures = currentSave.galleryImageNum;
        allImagePaths = currentSave.filePaths;
        SpawnPicture(Random.Range(0, 160));
    }
    void Update()
    {
        moveValue = moveAction.ReadValue<Vector2>();
        pos += moveValue.x * 5 * Time.deltaTime;
    }
    private void SpawnPicture(int id)
    {
        currentTexture = null;
        currentSprite = null;
        byte[] fileData;
        fileData = File.ReadAllBytes(allImagePaths[id]);
        currentTexture = new Texture2D(2,2);
        currentTexture.LoadImage(fileData);
        spriteRect = new Rect(0.0f, 0.0f, currentTexture.width, currentTexture.height);
        currentSprite = Sprite.Create(currentTexture, spriteRect, new Vector2(0.5f, 0));
        GameObject newPicture = Instantiate(artwork, new Vector3(0, -1.5f, -1), transform.rotation);
        if(currentTexture.height > 600)
        {
            newPicture.transform.localScale = new Vector3(0.5f, 0.5f, 1);
            newPicture.transform.GetChild(0).localScale = new Vector3(2, 2, 1);
        }
        newPicture.GetComponent<SpriteRenderer>().sprite = currentSprite;
        newPicture.transform.GetChild(0).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "\"" + Path.GetFileName(allImagePaths[id]) + "\"";
        newPicture.GetComponent<ArtController>().am = gameObject.GetComponent<ArtManager>();
    }
    [System.Serializable]
    public class SaveObject
    {
        public string playerName;
        public int musicPreference;
        public bool rich;
        public bool sensitiveFiles;
        public bool jumpscares;
        public bool indexedFiles;
        public int galleryImageNum;
        public List<string> filePaths;
    }
}
