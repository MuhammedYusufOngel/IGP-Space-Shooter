using UnityEngine;
using TMPro;

public class Skor : MonoBehaviour
{
    public static Skor _instance;
    public float skor = 0.0f;
    private float elapsedTime = 0.0f;
    private bool oldurdu_mu = false;
    private float puan_carpani = 10.0f;
    public TMP_Text skorText;
    public TMP_Text carpanText;
    private void Awake()
    {
        if (_instance == null)
            _instance = this;

        else
            Destroy(gameObject);
    }

    public void SkorEkle()
    {
        oldurdu_mu = true;
        if (elapsedTime < 2.0f)
        {
            puan_carpani *= 2;
        }
        else
        {
            puan_carpani = 10.0f;
        }

        oldurdu_mu = true;
        elapsedTime = 0.0f;
        skor += puan_carpani;
        skorText.text = skor.ToString();
    }

    private void Update()
    {
        if (oldurdu_mu && elapsedTime < 2.0f)
        {
            carpanText.text = "+" + puan_carpani.ToString();
        }
        else
        {
            carpanText.text = "";
        }

        elapsedTime += Time.deltaTime;
    }
}
