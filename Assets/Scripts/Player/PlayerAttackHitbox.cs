using UnityEngine;

public class PlayerAttackHitbox : MonoBehaviour
{
    [SerializeField] private int attackPower = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //接触したオブジェクトのタグがEnemyならば
        if (collision.CompareTag("Enemy"))
        {
            //接触した敵オブジェクトからEnemyHPスクリプトを取得
            //EnemyHP型のenemyHP変数を作成する。
            //他人(接触したオブジェクト)のコンポーネントを取得
            EnemyHp enemyHP = collision.GetComponent<EnemyHp>();

            //EnemyHPスクリプトがnullじゃないなら
            if (enemyHP != null)
            {
                //EnemyHPクラスのTakeDamageメソッドを呼び出す
                //TakeDamageメソッドに変数attackPowerの値を渡す(引数)
                enemyHP.TakeDamage(attackPower);
            }
        }
    }
}