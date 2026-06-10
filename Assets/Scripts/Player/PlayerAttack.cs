using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    //攻撃オブジェクト
    [SerializeField] private Collider2D attackCollider;
    //攻撃開始までの遅延時間
    [SerializeField] private float attackStartDelay = 0.2f; 
    //攻撃持続時間
    [SerializeField] private float attackTime = 0.3f;
    //攻撃中の判定は基本オフ
    private bool isAttacking = false;
    private Animator anim;
    // 【新しく追加】音管理スクリプトを入れる変数
    private PlayerSound playerSound;

    void Start()
    {
        attackCollider.enabled = false;
        anim = GetComponent<Animator>();
        playerSound = GetComponent<PlayerSound>(); 
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && isAttacking == false)
        {
            StartCoroutine(Attack());
        }
    }

    private IEnumerator Attack()
    {
        //攻撃なのでtrue
        isAttacking = true;
        //SEを鳴らす
        if (playerSound != null)
        {
            playerSound.PlayAttackSE();
        }
        //攻撃アニメーション
        anim.SetBool("Attack",true);
        //待機時間
        yield return new WaitForSeconds(attackStartDelay);
        //当たり判定起動
        attackCollider.enabled = true;
        //待機時間
        yield return new WaitForSeconds(attackTime);
        //当たり判定停止
        attackCollider.enabled = false;
        //攻撃アニメーションオフ
        anim.SetBool("Attack",false);
        //攻撃を終わらせるためfalse
        isAttacking = false;
    }
}
