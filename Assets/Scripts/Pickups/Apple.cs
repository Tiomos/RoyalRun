using UnityEngine;

public class Apple : Pickup

{
    [SerializeField] float moveSpeedBonus = 3f;
    [SerializeField] float moveSideSpeedBonus = 1f;

    LevelGenerator levelGenerator;

    public void Init(LevelGenerator levelGenerator)
    {
        this.levelGenerator = levelGenerator;
    }
    protected override void OnPickup()
    {
        levelGenerator.ChangeChunkMoveSpeed(moveSpeedBonus, moveSideSpeedBonus);
    }

        
}
