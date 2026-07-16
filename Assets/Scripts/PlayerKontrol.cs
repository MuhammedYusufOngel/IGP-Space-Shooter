using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerKontrol : MonoBehaviour
{
    public GameObject dusman1;
    public AudioSource _atesSesi;
    public GameObject _flash;
    public Transform _namlu;
    public GameObject _plazmaSablon;
    public Image _bar;
    float _canBar = 100.0f;
    Animator _animator;
    Rigidbody2D _rb;

    private float _puan;
    private float _puanCarpani;
    private bool _oldurduMu;
    private float _carpanSayim;

    Vector2 _hiz = Vector2.zero;
    void Start()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "dusman")
        {
            _canBar -= 10.0f;
            _bar.fillAmount = _canBar / 100.0f;
        }

        if (collision.gameObject.tag == "dusman_mermi")
        {
            _canBar -= 20.0f;
            _bar.fillAmount = _canBar / 100.0f;
        }

        if (_canBar <= 0)
        {
            Destroy(gameObject);
            SceneManager.LoadScene(0);
        }
    }

    public void AtesEt()
    {
        var yeniPlazma = GameObject.Instantiate(_plazmaSablon);
        yeniPlazma.transform.position = _namlu.position;
        _flash.SetActive(true);
        _atesSesi.Play();
    }

    public void PuanAl()
    {
        _puan = _puan + (1.0f * _puanCarpani);
        _puanCarpani = _puanCarpani * 2.0f;
        _oldurduMu = true;
        _carpanSayim = 0.0f;


        Debug.Log("Puan: " + _puan);
        Debug.Log("Puan Çarpanı: " + _puanCarpani);

        if (_oldurduMu)
        {
            Debug.Log("Puan: " + _puan);
            Debug.Log("Puan Çarpanı: " + _puanCarpani);

            _carpanSayim += Time.deltaTime;

            if (_carpanSayim > 3)
            {
                _puanCarpani = 1.0f;
                _oldurduMu = false;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            _animator.SetBool("yukariBasildiMi", true);
            if(_hiz.y < 0.8f)
                _hiz += Vector2.up*1.0f;
        }
        else
        {
            _animator.SetBool("yukariBasildiMi", false);
            _hiz = Vector2.zero;
        }

        if (Input.GetKey(KeyCode.S))
        {
            _animator.SetBool("asagiBasildiMi", true);
            if (_hiz.y > -0.8f)
                _hiz += Vector2.down * 1.0f;
        }
        else
        {
            _animator.SetBool("asagiBasildiMi", false);
        }

        if(Input.GetKey(KeyCode.D))
        {
            if (_hiz.x < 0.8f)
                _hiz += Vector2.right * 1.0f;
        }


        if (Input.GetKey(KeyCode.A))
        {
            if (_hiz.x > -0.8f)
                _hiz += Vector2.left * 1.0f;
        }

        if (Input.GetKeyDown(KeyCode.Space))
            AtesEt();

        _rb.linearVelocity = _hiz;
    }
}
