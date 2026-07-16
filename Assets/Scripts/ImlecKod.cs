using UnityEngine;
using UnityEngine.SceneManagement;

public class ImlecKod : MonoBehaviour
{
    public Transform _transform;
    bool isStart = true;
    void Start()
    {

    }
    public void LoadByIndex(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            _transform.position = new Vector3(-0.4f, 0.15f);
            isStart = true;
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            _transform.position = new Vector3(-0.4f, -0.23f);
            isStart = false;
        }
        if (Input.GetKeyDown(KeyCode.Space)){
            if (isStart)
                LoadByIndex(1);
            else
                LoadByIndex(-1);
        }

    }
}
