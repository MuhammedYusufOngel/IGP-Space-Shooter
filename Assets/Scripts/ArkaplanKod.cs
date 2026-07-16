using NUnit.Framework;
using System;
using System.Collections;
using UnityEngine;

public class ArkaplanKod : MonoBehaviour
{
    public Transform ArkaPlan;
    public float ArkaPlanHiz = 0.1f;

    public Transform Yildizlar;
    public float YildizlarHiz = 0.2f;

    public Transform Gezegen;
    public float GezegenHiz = 0.05f;

    public GameObject meteor;
    public GameObject dusman1;
    public GameObject yarasa;

    float elapsedTime = 0.0f;
    ArrayList value = new ArrayList();
    ArrayList dusmanlar = new ArrayList();
    int dusman_sayac = 0;

    private float _donguSuresi = 0.0f;

    void Start()
    {
        value.Add(0.7);
        value.Add(0.3);
        value.Add(-0.1);
        value.Add(-0.5);
    }

    // Update is called once per frame
    void Update()
    {
        ArkaPlan.position += Vector3.left * ArkaPlanHiz * Time.deltaTime;
        Yildizlar.position += Vector3.left * YildizlarHiz * Time.deltaTime;
        Gezegen.position += Vector3.left * GezegenHiz * Time.deltaTime;

        elapsedTime += Time.deltaTime;
        _donguSuresi += Time.deltaTime;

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

        if(_donguSuresi > 20.0f)
        {
            ArkaPlan.position = new Vector3(2.0f, 0.0f, 0.0f);
            Yildizlar.position = new Vector3(2.0f, 0.0f, 0.0f);
            Gezegen.position = new Vector3(1.0f, -0.6f, 0.0f);
            _donguSuresi = 0.0f;
        }
    }
}
