using UnityEngine;

public class Shield : Pickup
{
    [SerializeField] float shieldActiveTime = 3f;

    PlayerCollisionHandler playerCollisionHandler;

    public void Init(PlayerCollisionHandler playerCollisionHandler)
    {
        this.playerCollisionHandler = playerCollisionHandler;
    }

    protected override void OnPickup()
    {
        playerCollisionHandler.ActiveShield(shieldActiveTime);
    }
}
