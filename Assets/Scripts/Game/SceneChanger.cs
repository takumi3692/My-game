using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void SceneChange(string sceneName)
    {
        // コンソールにログを出力する（デバッグ用）
        Debug.Log("ボタンが押されました！遷移先: " + sceneName);
        
        SceneManager.LoadScene(sceneName);
    }
}

