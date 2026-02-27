using System.Numerics;
using TicTacToe.Game;

namespace TicTacToe.Components.Pages
{
    public partial class Home
    {
        private TicTacToeGame Game { get; set; } = null!;

        private Board? Board => Game?.Board;
        private Player? CurrentPlayer => Game?.CurrentPlayer;


        private TicTacToeAI PlayerX { get; set; } = new(FieldValue.X);
        private TicTacToeAI PlayerY { get; set; } = new(FieldValue.O);

        private IReadOnlyList<int> YCoordinates = [0, 1, 2];
        private IReadOnlyList<int> XCoordinates = [0, 1, 2];
        private int DrawsCount { get; set; }
        private static bool Started { get; set; }

        protected override async Task OnInitializedAsync()
        {
            //if (!Started)
            //{
            //  Started = true;
            //}

            InitializeGame();

            await base.OnInitializedAsync();
        }



        private void InitializeGame()
        {
            if (Game == null)
            {
                Game = new(PlayerX, PlayerY);
                _ = StartGame();
            }

        }

        private CancellationTokenSource? GameLoopCTS { get; set; }

        private int GamesCount => PlayerX.Score + PlayerY.Score + DrawsCount;

        private async Task StartGame()
        {
            try
            {
                GameLoopCTS?.Cancel();
                GameLoopCTS?.Dispose();
            }
            catch { }

            GameLoopCTS = new CancellationTokenSource();
            CancellationToken cancellationToken = GameLoopCTS.Token;

            if (Started)
            {
                return;
            }
            Started = true;


            using PeriodicTimer timer = new(TimeSpan.FromSeconds(1));

            while(GamesCount < 1000000)
            {
                var currentPlayer = Game.CurrentPlayer as TicTacToeAI;

                GameState gameState = currentPlayer!.MakeMove();
                if (gameState is GameState.WinO)
                {
                    await RestartGame();
                }
                else if (gameState is GameState.WinX)
                {
                    await RestartGame();
                }
                else if (gameState is GameState.Draw)
                {
                    DrawsCount += 1;
                    await RestartGame();
                }
            }

            PlayerX.DisableRandom = true;
            while (await timer.WaitForNextTickAsync(cancellationToken))
            {
                var currentPlayer = Game.CurrentPlayer as TicTacToeAI;

                GameState gameState = currentPlayer!.MakeMove();
                await RefreshUI();

                if (gameState is GameState.WinO)
                {
                    await Task.Delay(1000);
                    await RestartGame();
                }
                else if (gameState is GameState.WinX)
                {
                    await Task.Delay(1000);
                    await RestartGame();
                }
                else if (gameState is GameState.Draw)
                {
                    await Task.Delay(1000);
                    DrawsCount += 1;
                    await RestartGame();
                }
                await RefreshUI();
            }
        }




        private string GetPlayerCssString(int x, int y)
        {
            var fieldValue = Board?.GetField(x, y);

            return fieldValue switch
            {
                FieldValue.X => "is-x",
                FieldValue.O => "is-o",
                _ => BlockUI ? "blocked" : string.Empty
            };
        }

        private bool BlockUI { get; set; }

        private async Task HandlePlayerMove(int x, int y, Player player)
        {
            if (Game.IsEmptyField(x, y) && !BlockUI)
            {
                BlockUI = true;
                GameState gameState = Game.MakeMove(x, y, player);
                if (gameState is GameState.WinO)
                {
                    await Task.Delay(1000);
                    await RestartGame();
                }
                else if (gameState is GameState.WinX)
                {
                    await Task.Delay(1000);
                    await RestartGame();
                }
                else if (gameState is GameState.Draw)
                {
                    await Task.Delay(1000);
                    DrawsCount += 1;
                    await RestartGame();
                }
                BlockUI = false;
                await RefreshUI();
            }
        }



        private Task RestartGame()
        {
            Game.ResetGame();
            return Task.CompletedTask;
        }
        private async Task RefreshUI()
        {
            await InvokeAsync(StateHasChanged);
        }

    }
}
