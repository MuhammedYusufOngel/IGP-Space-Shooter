using System;
using System.Timers;
using UnityEngine;

public class AstreoidKod : MonoBehaviour
{
    public Transform _transform;
    public float _donmeHizi = 0.3f;
    public float _can = 100.0f;
    public float _maxCan = 100.0f;
    public Transform _canBari;
    public GameObject _barlar;
    public bool IsTimerEnabled;
    
    private float elapsedTime;
    private float damage = 25.0f;

    private float _yasamSuresi = 10.0f;

    void Start()
    {
        Destroy(gameObject, _yasamSuresi);
    }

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

        if(collision.gameObject.tag == "Player")
        {
            Destroy(gameObject);
        }
    }

    public void Dondur()
    {
        _transform.Rotate(0, 0, _donmeHizi);
    }

    // Update is called once per frame
    void Update()
    {
        Dondur();

        if (IsTimerEnabled)
        {
            elapsedTime += Time.deltaTime;

            if (elapsedTime > 3)
            {
                _barlar.SetActive(false);
                IsTimerEnabled = false;

                elapsedTime = 0;
            }
        }
    }
}
