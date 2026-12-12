# Royal Run
<img width="1581" height="816" alt="RR4" src="https://github.com/user-attachments/assets/3e57d647-4599-4f17-9093-ebe3f929ba26" />

A 3D checkpoint-based runner game developed using Unity and C#.

## ゲーム概要 | Game Overview

UnityとC#を使用して制作した3Dランナーゲームです。

プレイヤーは障害物を避けながらコインを集め、
制限時間内にチェックポイントを目指します。

リンゴを取得すると移動速度が上昇し、
障害物に衝突すると移動速度が低下します。

チェックポイントを通過すると制限時間が5秒追加され、
時間内に到達できなかった場合はゲームオーバーになります。

Royal Run is a 3D runner game where players collect
coins, avoid obstacles, and reach checkpoints
within a limited time.

Collecting apples increases movement speed,
while hitting obstacles decreases movement speed.
Passing a checkpoint adds five seconds to the timer.

## 使用技術 | Technologies

- Unity
- C#
- Object-Oriented Programming (OOP)
- Inheritance
- Abstract Classes
- Polymorphism
- Collision Detection
- Unity UI
- Git / GitHub

## 実装した主な機能 | Main Features

- プレイヤーの移動処理 (Player Movement)
- コイン取得システム (Coin Collection)
- スコア管理 (Score Management)
- リンゴによる加速処理 (Speed Boost)
- 障害物による減速処理 (Speed Reduction)
- チェックポイントシステム (Checkpoint System)
- 制限時間管理 (Countdown Timer)
- 制限時間の追加処理 (Time Extension)
- ゲームオーバー処理 (Game Over System)
- 継承を活用したアイテム設計 (Pickup Inheritance)

## ゲームルール | Game Rules

| アイテム・イベント | 効果 / Effect |
|---|---|
| Coin | スコア増加 / Increase Score |
| Apple | 移動速度上昇 / Increase Speed |
| Obstacle | 移動速度低下 / Decrease Speed |
| Checkpoint | 制限時間 +5秒 / Add 5 Seconds |
| Time Out | ゲームオーバー / Game Over |

## クラス設計・プログラム構成 | C# Architecture

アイテムの共通処理を抽象クラスにまとめ、
継承を活用することでコードの再利用性を高めています。

### アイテム構成図 | Pickup Architecture

```mermaid
classDiagram
    class Pickup {
        <<abstract>>
        OnPickup()
    }

    class Coin {
        OnPickup()
    }

    class Apple {
        OnPickup()
    }

    class ScoreManager {
        IncreaseScore()
    }

    Pickup <|-- Coin
    Pickup <|-- Apple
    Coin --> ScoreManager : Increase Score
```

### クラスの役割 | Class Responsibilities

| クラス名 | 主な役割 |
|---|---|
| Pickup | アイテムの共通処理・取得判定 |
| Coin | コイン取得・スコア加算 |
| Apple | アイテム取得による加速処理 |
| ScoreManager | スコア管理 |

### 活用したプログラミング技術

- 抽象クラス (Abstract Class)
- 継承 (Inheritance)
- ポリモーフィズム (Polymorphism)
- メソッドのオーバーライド (Method Overriding)
- コードの再利用 (Code Reusability)
- 当たり判定 (Collision Detection)
- ゲーム状態管理 (Game State Management)

## 工夫した点 | Technical Highlights

### 1. 継承を活用したアイテム設計

Pickupを抽象クラスとして作成し、
アイテムの回転や取得判定などの共通処理をまとめました。

CoinやAppleで個別の処理を実装することで、
コードの重複を減らし、拡張しやすい構成にしました。

### 2. 移動速度の変化

リンゴを取得するとプレイヤーの移動速度が上昇し、
障害物に衝突すると移動速度が低下する
システムを実装しました。

### 3. チェックポイントシステム

チェックポイントを通過するたびに
制限時間を5秒追加する処理を実装しました。

制限時間を設けることで、
緊張感のあるゲームプレイを実現しました。

### 4. スコア管理

コインを取得するとスコアが増加する
システムを実装しました。

## 学習内容・制作経験 | Development Experience

本作品の制作を通して、UnityとC#を使用した
3Dゲームの開発方法を学びました。

特に、抽象クラス、継承、ポリモーフィズムなどの
オブジェクト指向プログラミングについて理解を深めました。

また、アイテム管理、スコア管理、制限時間管理、
プレイヤーの移動速度制御について学びました。

## ゲーム画面 | Screenshots

### Main Menu
<img width="1577" height="832" alt="RR1" src="https://github.com/user-attachments/assets/eb0f3e39-7bdb-4dee-9bd2-2b677a8167ac" />
### Gameplay
<img width="1582" height="842" alt="スクリーンショット 2026-10-31 170739" src="https://github.com/user-attachments/assets/9cacee50-cc9f-4eaf-8c59-7bc5ed6ab1a4" />

### Checkpoint
<img width="1577" height="812" alt="RR2" src="https://github.com/user-attachments/assets/1e44a116-66ee-40dd-8fe7-92aaf77f591c" />

### Game Over
<img width="1431" height="815" alt="RR3" src="https://github.com/user-attachments/assets/6b514e97-b84d-4606-ae92-06791271401d" />

## ポートフォリオ | Portfolio

https://praveennegi1308.carrd.co/

## 制作者 | Developer

Praveen Negi

Game Programmer

Unity / C# / Unreal Engine / C++

