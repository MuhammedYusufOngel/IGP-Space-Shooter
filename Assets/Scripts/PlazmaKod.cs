using UnityEngine;

public class PlazmaKod : MonoBehaviour
{
    Rigidbody2D _rb;
    public float _hiz = 1.0f;
    [SerializeField]
    private float _isinYasamSuresi = 3.0f;
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.linearVelocity = Vector2.right * _hiz;
        Destroy(gameObject, _isinYasamSuresi);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "dusman")
        {
            Debug.Log("Çarpışma gerçekleşti!!");
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
    }
}
