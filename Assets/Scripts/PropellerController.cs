using UnityEngine;

public class PropellerController : MonoBehaviour
{
    public float wingSpeed = 3000f;
    

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0,0,wingSpeed * Time.deltaTime);
    }
}
