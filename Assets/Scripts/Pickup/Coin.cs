using UnityEngine;

public class Coin : Pickup
{
    [SerializeField] int scoreAmount = 100;
    [SerializeField] AudioClip CoinSound;
    ScoreManager scoreManager;

    public void Init(ScoreManager scoreManager)
    {
        this.scoreManager = scoreManager;
    }
    protected override void OnPickup()
    {
       scoreManager.IncreaseScore(scoreAmount);
       AudioSource.PlayClipAtPoint(CoinSound, transform.position);

    }
}
