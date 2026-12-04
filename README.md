# AS1_Lesson06
## 2026-12-01
 - 波打つ敵キャラクターの実装
 - 追跡する敵キャラクターの実装
 - 一定の間隔で敵を出現させるスポナーの実装

 ### 波打つ敵キャラクター（[Enemy2.cs](https://github.com/MAJIMUN-kobo/2026_AS1_Lesson06/blob/main/Assets/_AS1_Lesson06/Scripts/Enemy2.cs)）
 - Sinを使った波の動き

 ### 追跡する敵キャラクター（[Enemy3.cs](https://github.com/MAJIMUN-kobo/2026_AS1_Lesson06/blob/main/Assets/_AS1_Lesson06/Scripts/Enemy3.cs)）
 - SinとCosを使った追跡

 ### スポナー（[Spawner.cs](https://github.com/MAJIMUN-kobo/2026_AS1_Lesson06/blob/main/Assets/_AS1_Lesson06/Scripts/Spawner.cs)）
 - 時間を計測して、一定時間毎にオブジェクトを複製

<img width="480" height="270" alt="movie_003" src="https://github.com/user-attachments/assets/94bcc235-8afe-4720-bab9-5fc10ae6ef39" />
<br>

## 2026-11-24
### 自習課題
<br>

## 2026-11-17
- Instantiate: オブジェクトの生成
- OnTriggerEnter2D: 重なる衝突判定

### 敵キャラクター([Enemy.cs](https://github.com/MAJIMUN-kobo/2026_AS1_Lesson06/blob/main/Assets/_AS1_Lesson06/Scripts/Enemy.cs))
 - 弾丸との衝突判定を追加

### プレイヤーキャラクター([Player.cs](https://github.com/MAJIMUN-kobo/2026_AS1_Lesson06/blob/main/Assets/_AS1_Lesson06/Scripts/Player.cs))
 - 弾丸の生成と発射を追加
 - 敵との衝突判定を追加

<img width="480" height="270" alt="as1_lesson06_20261117" src="https://github.com/user-attachments/assets/93d92aed-4d06-4bd8-b6ba-f16a076086b2" />

## 2026-11-10 Update.
### 敵キャラクター([Enemy.cs](https://github.com/MAJIMUN-kobo/2026_AS1_Lesson06/blob/main/Assets/_AS1_Lesson06/Scripts/Enemy.cs))の実装
 - Translate()で左に移動し続ける
 - SetActive()で死亡表現

### プレイヤーキャラクター([Player.cs](https://github.com/MAJIMUN-kobo/2026_AS1_Lesson06/blob/main/Assets/_AS1_Lesson06/Scripts/Player.cs))の実装
 - Translate()とキーボード入力での移動
 - SetActive()で死亡表現

<img width="480" height="270" alt="as1_lesson06_20261110" src="https://github.com/user-attachments/assets/c6e86577-185a-432f-a47a-37e598fb5e36" />


