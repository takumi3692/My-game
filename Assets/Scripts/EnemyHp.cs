using UnityEngine;
using System.Collections;

public class EnemyHp : MonoBehaviour
{
    //現在のHP
    [SerializeField] private int hp = 3;
    //無敵時間
    [SerializeField] private float invincibleTime = 0.5f;
    //点滅表示の時間
    [SerializeField] private float blinkingTime = 0.1f;
    //無敵時間中true
    private bool isInvincible = false;
    private SpriteRenderer sr;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(int damageValue)
    {
        //HPがすでに0なら処理を中断
        if (hp <= 0 || isInvincible) return;
        //damageの数値をHPから引く
        hp -= damageValue;
        //無敵と点滅の処理
        StartCoroutine(BecomeInvincible());
        //コンソールに表示
        Debug.Log(gameObject.name + "に" + damageValue + "のダメージ 残りHP:" + hp);
        
        //HPが0以下の場合
        if (hp <= 0)
        {
            //HPの最低値を固定
            hp = 0;
            // 1. コライダーを無効化して接触判定を消す
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.enabled = false;
            }

            // 2. 物理演算のシミュレーションを完全に停止する
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.simulated = false; 
            }
            Destroy(gameObject);
        }
    }

    private IEnumerator BecomeInvincible()
    {
        //無敵中true
        isInvincible = true;
        //タイマー設置
        float timer = 0f;

        //timerが指定時間を過ぎるまでループ
        while(timer < invincibleTime)
        {
            //透明と不透明を繰り返す
            sr.enabled = !sr.enabled;
            //タイマーに点滅時間を加算
            timer += blinkingTime;
            //点滅時間分処理を停止してからループ再開
            yield return new WaitForSeconds(blinkingTime);
        }

        //不透明に戻す
        sr.enabled = true;
        //無敵時間が終わったのでfalse
        isInvincible = false;

    }
}
