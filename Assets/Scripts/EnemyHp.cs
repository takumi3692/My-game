using UnityEngine;

public class EnemyHp : MonoBehaviour
{
    [SerializeField] private int hp = 3;
    
    public void TakeDamage(int damageValue)
    {
        //HPがすでに0なら処理を中断
        if (hp <= 0) return;
        //damageの数値をHPから引く
        hp -= damageValue;
        //コンソールに表示
        Debug.Log(gameObject.name + "に" + damageValue + "のダメージ 残りHP:" + hp);
        
        //HPが0以下の場合
        if (hp <= 0)
        {
            //HPの最低値を固定
            hp = 0;
            //敵を削除
            Destroy(gameObject);
        }
    }
}
