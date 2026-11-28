public static class GameSession
{
    public static bool SkipTitle;            // true depois que o jogador passou pela tela de título
    public static bool ShowRankingOnMenu;    // abre o ranking ao voltar de uma partida
    public static int LastScore;
    public static int LastRankPosition = -1; // posição do último recorde (para destacar)
}