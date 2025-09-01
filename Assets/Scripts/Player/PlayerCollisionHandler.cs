using System.Collections;
using UnityEditor.EditorTools;
using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{
    [Header("Hit settings")]
    [Tooltip("Time beatwen the collisions")]
    [SerializeField] float collisionCooldown = 1f; // czas między kolizjami (1 sekunda)
    [Tooltip("How much speed will be reduced when hit the obstacle")]
    [SerializeField] float adjustChangeMoveSpeedAmount = -2f;
    [SerializeField] float adjustSideChangeMoveSpeedAmount = -1f;
    [SerializeField] float invulnerabilityDuration = 1f;
    [Header("Animation of the hit")]
    [SerializeField] Animator animator;
    [Header("Power Up Effecets")]
    [SerializeField] GameObject shieldEffectObject;
    float lastCollisionTime = -Mathf.Infinity; // zapamiętuje czas ostatniej kolizji
    private float gameStartTime;
    bool isShieldActive = false;

    LevelGenerator levelGenerator;

    void Start()
    {
        levelGenerator = FindAnyObjectByType<LevelGenerator>();
        gameStartTime = Time.time;
    }

    const string hitString = "Hit";
    void OnCollisionEnter(Collision other)
    {
        // Gracz nie może kolidować przez pierwszą sekundę
        if (Time.time - gameStartTime < invulnerabilityDuration)
            return;

        if (Time.time - lastCollisionTime < collisionCooldown)
            return; // Zbyt wcześnie, pomiń kolizję

        if (isShieldActive == true)
            return;

        levelGenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeedAmount, adjustSideChangeMoveSpeedAmount);
        lastCollisionTime = Time.time;
        animator.SetTrigger(hitString);
    }

    public void ActiveShield(float duration)
    {
        StartCoroutine(ShieldRoutine(duration));
    }

    IEnumerator ShieldRoutine(float duration)
    {
        isShieldActive = true;

        shieldEffectObject.SetActive(true);

        yield return new WaitForSeconds(duration);
        shieldEffectObject.SetActive(false);
        isShieldActive = false;
    }

}
