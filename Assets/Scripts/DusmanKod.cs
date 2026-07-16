using UnityEngine;

public class DusmanKod : MonoBehaviour
{
    private float elapsedTime = 0.0f;
    private float can_bari_gorunme_suresi = 0.0f;
    public GameObject _mermi;
    public GameObject _namlu_1;
    public GameObject _namlu_2;

    public float _can = 100.0f;
    public Transform _canBari;
    public GameObject _barlar;
    public bool IsTimerEnabled;

    private float damage = 25.0f;

    private float _yasamSuresi = 10.0f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "mermi")
        {
            _can -= damage;
            _canBari.localScale -= new Vector3(damage / 200, 0, 0);
            _canBari.position -= new Vector3(damage / 400, 0, 0);

            _barlar.SetActive(true);

            if (_can <= 0)
            {
                Skor._instance.SkorEkle();
                Destroy(gameObject);
            }

            IsTimerEnabled = true;
        }
    }

    void Start()
    {
        Destroy(gameObject, _yasamSuresi);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * 0.5f * Time.deltaTime;

        elapsedTime += Time.deltaTime;

        if (elapsedTime > 1.0f)
        {
            var _yeniMermi = GameObject.Instantiate(_mermi);
            var _yeniMermi2 = GameObject.Instantiate(_mermi);
            _yeniMermi.transform.position = _namlu_1.transform.position;
            _yeniMermi2.transform.position = _namlu_2.transform.position;
            elapsedTime = 0.0f;
        }

        if (IsTimerEnabled)
        {
            can_bari_gorunme_suresi += Time.deltaTime;

            if (can_bari_gorunme_suresi > 3)
            {
                _barlar.SetActive(false);
                IsTimerEnabled = false;

                can_bari_gorunme_suresi = 0;
            }
        }
    }
}
