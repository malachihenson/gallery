using UnityEngine;

public class ArtController : MonoBehaviour
{
    public ArtManager am;
    public bool destroyObj;
    private int moveSpeed = -5;
    void Start()
    {
        
    }
    void Update()
    {
        if(am.moveValue.x != 0)
        {
            transform.Translate(new Vector3(am.moveValue.x * moveSpeed * Time.deltaTime, 0, 0));
        }
        if(transform.position.x < -40 || transform.position.x > 40)
        {
            if(destroyObj)
            {
                Destroy(gameObject);
            }
        }
    }
}
