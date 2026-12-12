using UnityEngine;

public class playerCollisionHandler : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float CollisionCooldown = 1f; 
    [SerializeField] float speedAdjustAmount = -2f;

    const string HIT_TRIGGER = "Hit";

    float coolDownTimer = 0f;

    Level_Generator levelGenerator;

    void Start()
    {
        levelGenerator = FindAnyObjectByType<Level_Generator>();
    }

    void Update()
    {
      coolDownTimer += Time.deltaTime;
        
    }

    void OnCollisionEnter(Collision other)
    {
        if (coolDownTimer < CollisionCooldown)return;
        {
            levelGenerator.ChangeChunkMoveSpeed(speedAdjustAmount);
            animator.SetTrigger(HIT_TRIGGER);
            coolDownTimer = 0f;
        }
    }
}
       
        
