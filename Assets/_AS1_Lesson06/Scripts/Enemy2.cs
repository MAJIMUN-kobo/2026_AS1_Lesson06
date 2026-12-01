using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

/* 「敵(Enemy2)」キャラクターのクラス
 * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
 * ■　やること
 *      - 縦に波打つように左へ移動する
 *      - 弾に当たると「死亡」
 *      
 * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
 */
public class Enemy2 : MonoBehaviour
{
    // === 変数の宣言（フィールド）
    private float moveSpeed = 3.0f;     // 左に移動する速さ
    private float waveSpeed = 5.0f;     // 振動の速さ
    private float amplitude = 1.0f;     // 振動の幅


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
        // ★ 縦に波打つように左へ移動する
        var sx = moveSpeed;                                                     // 横の移動幅
        var sy = Mathf.Sin(Time.time * (waveSpeed / amplitude)) * amplitude;    // 縦の移動幅

        // ----------------------
        // Sin(角度 * (波の速さ / 振動幅)) * 振動幅

        // 座標を更新する
        transform.Translate(-moveSpeed * Time.deltaTime, sy * Time.deltaTime, 0);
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
