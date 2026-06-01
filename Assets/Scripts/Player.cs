using UnityEngine;

public class Player : MonoBehaviour
{
    //[SerializeField]によってUnity上で変更可能
    [SerializeField] private float moveSpeed = 10.0f;
    [SerializeField] private float jumpForce = 10.0f;
    [SerializeField] private Transform groundChecker;
    [SerializeField] private float checkerRadius = 0.1f;
    //LayerMaskはLayerの可否が判定可能
    [SerializeField] private LayerMask groundLayer;
    //Rigidbody2Dを入れる箱
    private Rigidbody2D rb;
    //VectorはXとYを扱う
    private Vector2 defaultScale;
    //地面の設置可否判定
    private bool isGround;
    //Animatorを入れる箱
    private Animator anim;
    

    //開始時に一度だけ処理する
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        //transform.localScaleはもともとの大きさ
        defaultScale = transform.localScale;

    }

    //1フレームごとに処理する
    void Update()
    {
        Walk();
        Jump();
    }

    private void Walk()
    {
        float direction = Input.GetAxisRaw("Horizontal");
        rb.linearVelocityX = direction * moveSpeed;

        //右に進んでいたら
        if(direction > 0)
        {
            //デフォルトのまま
            transform.localScale = defaultScale;
        }
        //左に進んでいたら
        else if(direction < 0)
        {
            //反転
            transform.localScale = new Vector2(-defaultScale.x,defaultScale.y);
        }

        //歩行しているときに
        if (direction != 0)
        {
            //歩行アニメーション
            anim.SetBool("Walk",true);
        }
        else
        {
            //歩行アニメーションオフ
            anim.SetBool("Walk",false);
        }
    }

    private void Jump()
    {
        //OverlapCircleは見えない円を生成し範囲内のレイヤーを検出可能
        if(Physics2D.OverlapCircle(groundChecker.position,checkerRadius,groundLayer))
        {
            isGround = true;
        }
        else
        {
            isGround = false;
        }

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && isGround == true)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }


}
