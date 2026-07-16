using UnityEngine;

public class DusmanSinKod : MonoBehaviour
{
    float x = 0.0f;
    private float _isinYasamSuresi = 6.0f;
    void Start()
    {
        Destroy(gameObject, _isinYasamSuresi);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player" || collision.gameObject.tag == "mermi")
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        transform.position += new Vector3(-(1.0f * x * Time.deltaTime), Mathf.Sin(5.0f * x) * Time.deltaTime / 3);

        if (x > 90.0f) x -= 0.001f;
        else if(x >= 0.0f)
            x += 0.001f;
    }
}
