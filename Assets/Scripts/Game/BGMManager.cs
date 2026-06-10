using UnityEngine;

public class BGMManager : MonoBehaviour
{
    //再生中のBGMを保存
    private static BGMManager instance = null;

    //AwakeはStartよりも先にobjectが生成された瞬間に呼ばれる
    void Awake()
    {
        //すでにほかのBGMManagerが存在するとき
        if (instance != null)
        {
            //それを破壊し、重複を防ぐ
            Destroy(gameObject);
            return;
        }
        //初めて生成されたBGMManagerなら、これを登録する
        instance = this;
        //このobjectをシーン移行時に破壊不可にする
        DontDestroyOnLoad(gameObject);
    }
}
