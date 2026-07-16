using TMPro;
using UnityEngine;

public class DenemeKod : MonoBehaviour
{
    [SerializeField]
    float x = 0.01f;

    [SerializeField]
    float hiz = 0.1f;

    [SerializeField]
    TextMeshProUGUI yazi;

    Vector3 position = new Vector3(0.0f, 0.0f, 0.0f);
    Vector3 ileri = new Vector3(1.0f, 1.0f, 0.0f);
    void Start()
    {
        
    }

    void Update()
    {
        position.x = x;

        if(Input.GetKey(KeyCode.LeftArrow))
        {
            transform.position += -Vector3.up*hiz*Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.position += Vector3.up * hiz * Time.deltaTime;
        }
    }
}
