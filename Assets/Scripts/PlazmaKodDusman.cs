using UnityEngine;

public class PlazmaKodDusman : MonoBehaviour
{
    Rigidbody2D _rb;
    public float _hiz = 1.0f;
    private float _yasamSuresi = 10.0f;
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.linearVelocity = Vector2.left * _hiz;
        Destroy(gameObject, _yasamSuresi);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
    }
}
