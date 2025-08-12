using System;

public static partial class Enums
{
    public enum Sfx
    {
        None = -1,
        JumpRock = 0,
        SwordAttackNotParry = 1,
        SwordAttackParry = 2,
    };

    public enum Bgm
    {
        None = -1,
        BattleMusic = 0,
    };

    public enum ActorAnimationType
    {
        Idle,
        Run,
        Attack,
        Jump,
        Bounce,
        BounceParry,
        Parry,
    }
}