using UnityEngine;
using TMPro;
public class DialogManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dialogText;
    [SerializeField] private AudioSource dialogSource;
    [SerializeField] private AudioClip[] dialogLines;
    void Start()
    {
        dialogText.text = "";
    }
    void Update()
    {
        
    }
    public void DialogLine(int id)
    {
        
    }
}
