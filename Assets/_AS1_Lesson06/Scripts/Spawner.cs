using UnityEngine;

/* 「スポナー」のクラス
 * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
 * ■　やること
 *      - 一定時間ごとに敵を「出現」させる
 *      
 * ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
 */
public class Spawner : MonoBehaviour
{
    // === フィールド === //
    public GameObject spawnPrefab;     // 生成するプレハブの変数

    private float _spawnInterval = 1.0f;      // 生成間隔の変数
    private float _spawnTimer = 0.0f;         // 生成タイマーの変数

    void Start()
    {
        
    }


    void Update()
    {
        _spawnTimer += Time.deltaTime;      // タイマーを加算する

        if(_spawnTimer >= _spawnInterval)
        {
            Spawn();       // 出現処理を実行
            
            _spawnTimer = 0.0f;  // タイマーをリセット
        }
    }


    /// <summary>
    /// 出現メソッド
    /// </summary>
    public void Spawn()
    {
        Vector3 randomPosition = Vector3.zero;
        randomPosition.x = 10;
        randomPosition.y = Random.Range( -4f, 4f );

        GameObject clone = Instantiate(spawnPrefab, randomPosition, Quaternion.Euler(0, 0, 0));     // プレハブを生成する
    }
}
