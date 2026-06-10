using UnityEngine;

public class EnemyWallChecker : MonoBehaviour
{
    //EnemyのTransform
    [SerializeField] private Transform enemy;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //enemyがnullの場合処理を中断
        if(enemy == null) return;
        
        //Wallを検知した場合
        if(collision.CompareTag("Ground"))
        {
            //現在の方向と反対にする
            enemy.localScale = new Vector2(-enemy.localScale.x,enemy.localScale.y);
        }
    }
}
