public static class GameConstants
{
    public static class Scenes
    {
        public const string MainMenu = "MainMenu";
        public const string Level1 = "Level1";
        public const string Level2 = "Level2";
        public const string GameOver = "GameOver";
    }

    public static class Tags
    {
        public const string Player = "Player";
        public const string Enemy = "Enemy";
        public const string Spike = "Spike";
        public const string Void = "Void";
    }

    public static class Audio
    {
        public const string MenuTheme = "MenuTheme";
        public const string LevelOne = "LevelOneTheme";
        
        public const string Jump = "Jump";
        public const string Damage = "Hurt";
        public const string Death = "Death";
        public const string Click = "Click";
        public const string Confirm = "Confirm";
        public const string Cancel = "Cancel";
        public const string EnemyDeath = "GumbaDeath";
        public const string Respawn = "Respawn";
        public const string Victory = "Won";
        public const string Coin = "Coin";
    }

    public static class UI
    {
        public const string PlayBtn = "PlayBtn";
        public const string SalirBtn = "SalirBtn";
        
        public const string Corazon1 = "Corazon1";
        public const string Corazon2 = "Corazon2";
        public const string Corazon3 = "Corazon3";
        public const string ScoreLabel = "ScoreLabel";
        public const string TimeLabel = "TimeLabel";
        
        public const string ToastLabel = "Label";
        public const string FadeOverlay = "FadeOverlay";

        public const string ButtonVisible = "button-visible";
        public const string CorazonVacio = "corazon-vacio";
    }

    public static class AnimatorParams
    {
        public const string IsRunning = "isRunning";
        public const string IsJumping = "isJumping";
        public const string IsGrounded = "isGrounded";
        public const string IsWalking = "isWalking";
        public const string VelocityY = "velocityY";
        public const string Speed = "Speed";
    }

    public static class GameObjects
    {
        public const string RespawnPoint = "RespawnPoint";
        public const string HeadController = "HeadController";
    }

    public static class Layers
    {
        public const string Ground = "Ground";
        public const string Player = "Player";
        public const string Enemy = "Enemy";
    }
}
