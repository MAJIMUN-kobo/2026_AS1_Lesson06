using UnityEngine;

/* 「敵(Enemy3)」キャラクターのクラス
 * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
 * ■　やること
 *      - プレイヤーを追いかけるように移動する
 *      - 弾に当たると「死亡」
 *      
 * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
 */
public class Enemy3 : MonoBehaviour
{
    // === 変数の宣言（フィールド）
    public Transform target;            // 追いかけるターゲット
    private float moveSpeed = 3.0f;     // 左に移動する速さ


    /// <summary>
    /// 初期化処理メソッド
    /// </summary>
    void Start()
    {
        
    }

    /// <summary>
    /// 更新処理メソッド
    /// </summary>
    void Update()
    {
        Movement();     // 移動処理を実行
    }


    /// <summary>
    /// 移動メソッド
    /// </summary>
    public void Movement()
    {
        // ★ プレイヤーを追いかけるように移動する
        // ① 自分と相手の座標の差分を計算する
        float dx = target.position.x - transform.position.x;
        float dy = target.position.y - transform.position.y;

        // ② 座標から角度を計算する
        float angle = Mathf.Atan2(dy, dx);

        // ③ SinとCosを使って移動ベクトルを計算する
        var sx = Mathf.Cos(angle) * moveSpeed;     // 横の移動幅
        var sy = Mathf.Sin(angle) * moveSpeed;     // 縦の移動幅

        // 座標を更新する
        transform.Translate(sx * Time.deltaTime, sy * Time.deltaTime, 0);
    }


    /// <summary>
    /// 死亡処理メソッド
    /// </summary>
    public void Dead()
    {
        // 「隠す」
        gameObject.SetActive( false );
    }


    /// <summary>
    /// 重複衝突
    /// ----------------------
    /// Collider2Dの[isTrigger]にチェックが入っている場合の判定
    /// </summary>
    void OnTriggerEnter2D( Collider2D hitObject )
    {
        Debug.Log("hage");

        // タグが[Bullet]という文字列のオブジェクトのみ判定
        // 👉 [相手のtag]が[Bulletの文字列]と等しいか？？
        if( hitObject.transform.tag == "Bullet" )
        {
            Debug.Log("Hit!!!");
            Dead();     // 隠す

            hitObject.gameObject.SetActive(false);
        }
    }
}
