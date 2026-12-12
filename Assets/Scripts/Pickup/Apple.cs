using UnityEngine;

public class Apple : Pickup
{
    [SerializeField] float speedAdjustAmount = 3f;
    [SerializeField] AudioClip AppleSound;

    Level_Generator levelGenerator;

    public void Init(Level_Generator generator)
    {
        levelGenerator = generator;
    }
    protected override void OnPickup()
    {
        levelGenerator.ChangeChunkMoveSpeed(speedAdjustAmount);
        // Implement apple pickup logic here
        Debug.Log("Apple picked up!");
        AudioSource.PlayClipAtPoint(AppleSound, transform.position);
    }

}
