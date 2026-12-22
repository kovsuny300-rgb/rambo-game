namespace RamboGame.Data
{
    public enum WeaponType
    {
        M60Rifle = 0,
        HeavyMG = 1,
        SpreadShotgun = 2,
        RocketLauncher = 3,
        KhmerFireBow = 4
    }

    public enum DifficultyLevel
    {
        Recruit = 0,
        Commando = 1,
        RamboHardcore = 2
    }

    public enum PlayerState
    {
        Idle,
        Run,
        Jump,
        Fall,
        Crouch,
        Hurt,
        Dead
    }

    public enum EnemyState
    {
        Idle,
        Patrol,
        Alert,
        Attack,
        Dead
    }

    public enum PickupType
    {
        HeavyMG,
        SpreadShotgun,
        RocketLauncher,
        KhmerFireBow,
        AmmoRefill,
        GrenadePack,
        Medkit,
        ExtraLife,
        ShieldBuff
    }

    public enum GamePlayState
    {
        MainMenu,
        Playing,
        Paused,
        StageClear,
        GameOver,
        Victory
    }

    public enum SfxType
    {
        RifleShot,
        HeavyMgShot,
        ShotgunBlast,
        RocketLaunch,
        FireBowShot,
        KnifeSlash,
        GrenadeThrow,
        GrenadeBounce,
        Explosion,
        Jump,
        Land,
        PlayerHurt,
        PlayerDeath,
        EnemyHit,
        EnemyDeath,
        Pickup,
        PowRescued,
        Checkpoint,
        MineBeep,
        UiClick
    }

    public enum MusicTrack
    {
        None,
        Title,
        AngkorJungle,
        TempleOutpost,
        BossBattle,
        StageClear,
        GameOver
    }
}
