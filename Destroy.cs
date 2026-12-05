using UnityEngine;

public class Destroy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 2f);
        print("Se destruye el objeto!");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
