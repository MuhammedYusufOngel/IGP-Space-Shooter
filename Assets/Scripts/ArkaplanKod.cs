using NUnit.Framework;
using System;
using System.Collections;
using UnityEngine;

public class ArkaplanKod : MonoBehaviour
{
    [Header("Parallax Katmanları")]
    public Transform ArkaPlan;
    public float ArkaPlanHiz = 0.1f;

    public Transform Yildizlar;
    public float YildizlarHiz = 0.2f;

    public Transform Gezegen;
    public float GezegenHiz = 0.05f;

    [Header("Düşman Prefabları")]
    public GameObject meteor;
    public GameObject dusman1;
    public GameObject yarasa;

    float elapsedTime = 0.0f;
    ArrayList value = new ArrayList();
    ArrayList dusmanlar = new ArrayList();
    int dusman_sayac = 0;

    // Parallax: Her katmanın sprite genişliği ve başlangıç konumları
    private float _arkaplanGenislik;
    private float _yildizlarGenislik;
    private float _gezegenGenislik;

    private Vector3 _arkaplanBaslangic;
    private Vector3 _yildizlarBaslangic;
    private Vector3 _gezegenBaslangic;

    void Start()
    {
        value.Add(0.7);
        value.Add(0.3);
        value.Add(-0.1);
        value.Add(-0.5);

        // Parallax: Sprite genişliklerini al ve başlangıç pozisyonlarını kaydet
        _arkaplanBaslangic = ArkaPlan.position;
        _yildizlarBaslangic = Yildizlar.position;
        _gezegenBaslangic = Gezegen.position;

        SpriteRenderer arkaplanSR = ArkaPlan.GetComponent<SpriteRenderer>();
        SpriteRenderer yildizlarSR = Yildizlar.GetComponent<SpriteRenderer>();
        SpriteRenderer gezegenSR = Gezegen.GetComponent<SpriteRenderer>();

        _arkaplanGenislik = arkaplanSR != null ? arkaplanSR.bounds.size.x : 10f;
        _yildizlarGenislik = yildizlarSR != null ? yildizlarSR.bounds.size.x : 10f;
        _gezegenGenislik  = gezegenSR  != null ? gezegenSR.bounds.size.x  : 10f;
    }

    // Update is called once per frame
    void Update()
    {
        // Parallax: Farklı hızlarda sola kaydır
        ArkaPlan.position += Vector3.left * ArkaPlanHiz * Time.deltaTime;
        Yildizlar.position += Vector3.left * YildizlarHiz * Time.deltaTime;
        Gezegen.position += Vector3.left * GezegenHiz * Time.deltaTime;

        // Parallax: Katman ekran dışına çıktığında başlangıç konumuna geri sar
        ParallaxDongu(ArkaPlan, ref _arkaplanBaslangic, _arkaplanGenislik);
        ParallaxDongu(Yildizlar, ref _yildizlarBaslangic, _yildizlarGenislik);
        
        if(Gezegen.position.x < -3.5f)
        {
            Gezegen.position = _gezegenBaslangic;
        }

        elapsedTime += Time.deltaTime;

        if(elapsedTime > 2.0f)
        {
            var rnd = UnityEngine.Random.Range(0, 4);
            if(dusman_sayac == 5)
            {
                var yeniDusman = GameObject.Instantiate(dusman1);
                yeniDusman.transform.position = new Vector3(2, Convert.ToSingle(value[rnd]));
                dusmanlar.Add(yeniDusman);
                dusman_sayac = 0;
            }
            else
            {
                var yeniDusman = GameObject.Instantiate(meteor);
                yeniDusman.transform.position = new Vector3(2, Convert.ToSingle(value[rnd]));
                dusmanlar.Add(yeniDusman);
                dusman_sayac++;
            }

            var yarasaDusman = GameObject.Instantiate(yarasa);
            yarasaDusman.transform.position = new Vector3(2,Convert.ToSingle(value[rnd]));
            dusmanlar.Add(yarasaDusman);
            elapsedTime = 0.0f;
        }

        foreach (GameObject dusman in dusmanlar)
        {
            if(dusman == null)
            {
                continue;
            }
            dusman.transform.position += Vector3.left * 0.5f * Time.deltaTime;
        }
    }

    /// <summary>
    /// Parallax döngüsü: Katman sprite genişliği kadar sola kaydığında
    /// başlangıç konumuna geri döndürülerek sonsuz scroll efekti sağlanır.
    /// </summary>
    private void ParallaxDongu(Transform katman, ref Vector3 baslangic, float spriteGenislik)
    {
        // Katman, başlangıç noktasından sprite genişliği kadar sola kaydıysa geri sar
        if (baslangic.x - katman.position.x >= spriteGenislik - 4f)
        {
            float fark = baslangic.x - katman.position.x - spriteGenislik + 4f;
            katman.position = new Vector3(baslangic.x - fark, katman.position.y, katman.position.z);
        }
    }
}
