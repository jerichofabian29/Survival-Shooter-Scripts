using UnityEngine;

public class CamereFollow : MonoBehaviour
{
    public bool isForMinimapCamera = false;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(GameObject.FindGameObjectWithTag("Player") != null)
        {
            if(isForMinimapCamera == false)
            {
                float zPositiion = GameObject.FindGameObjectWithTag("Player").transform.position.z + 15f;
                transform.position = new Vector3(GameObject.FindGameObjectWithTag("Player").transform.position.x, transform.position.y, zPositiion);
            }
            else
            {
               transform.position = new Vector3(GameObject.FindGameObjectWithTag("Player").transform.position.x, transform.position.y, GameObject.FindGameObjectWithTag("Player").transform.position.z);
            }
        }
    }
}
