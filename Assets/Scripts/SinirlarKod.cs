using UnityEngine;

public class SinirlarKod : MonoBehaviour
{
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            collision.gameObject.transform.position = new Vector3(-1.5f, 0.0f, 0.0f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
