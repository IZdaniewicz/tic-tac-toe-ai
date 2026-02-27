using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Numerics;
using static TicTacToe.Game.Board;

namespace TicTacToe.Game
{
    public class TicTacToeGame
    {
        public Board Board { get; private set; } = new();



        private Player? StartingPlayer { get; set; }
        private Player PlayerOne { get; set; }
        private Player PlayerTwo { get; set; }
        public Player? CurrentPlayer { get; private set; }


        public TicTacToeGame(Player playerOne, Player playerTwo)
        {
            PlayerOne = playerOne;
            PlayerTwo = playerTwo;

            playerOne.SetGame(this);
            playerTwo.SetGame(this);

            ResetGame();
        }

        public void ResetGame()
        {
            Board.ResetBoard();
            StartingPlayer = StartingPlayer is null || StartingPlayer == PlayerTwo ? PlayerOne : PlayerTwo;
            CurrentPlayer = StartingPlayer;
        }

        public bool IsEmptyField(int x, int y)
        {
            return Board.IsEmpty(x, y);
        }


        public GameState MakeMove(int x, int y, Player player)
        {
            if (player != CurrentPlayer)
            {
                throw new InvalidOperationException("Nie prawidłowy gracz");
            }

            Board.SetField(x, y, CurrentPlayer.Field);
            if (Board.FindWinner() is FieldValue fieldValue)
            {
                CurrentPlayer = player == PlayerOne ? PlayerTwo : PlayerOne;
                if (fieldValue is FieldValue.X)
                {
                    return GameState.WinX;
                }
                else
                {
                    return GameState.WinO;
                }
            }

            CurrentPlayer = player == PlayerOne ? PlayerTwo : PlayerOne;
            if (Board.IsFull())
            {
                return GameState.Draw;
            }

            return GameState.Ongoing;
        }
    }

    public enum GameState
    {
        Ongoing = 0,
        WinX = 1,
        WinO = 2,
        Draw = 3
    }

    public class Player
    {
        //public override bool Equals(object? obj)
        //{
        //    return obj is Player player &&
        //           Field == player.Field;
        //}

        //public override int GetHashCode()
        //{
        //    return HashCode.Combine(Field);
        //}

        //public static bool operator ==(Player p1, Player p2)
        //{
        //    return p1.Field == p2.Field;
        //}
        //public static bool operator !=(Player p1, Player p2)
        //{
        //    return p1.Field != p2.Field;
        //}

        public FieldValue Field { get; set; }
        public TicTacToeGame? CurrentGame { get; private set; }
        public Player(FieldValue field)
        {
            Field = field;
        }

        public void SetGame(TicTacToeGame game)
        {
            CurrentGame = game;
        }

        public int Score { get; set; } = 0;

    }



    public class Board
    {
        private FieldValue[][] _board;

        public Board()
        {
            _board = new FieldValue[3][];
            ResetBoard();
        }

        public void ResetBoard()
        {
            for (int i = 0; i < 3; i++)
            {
                _board[i] = [FieldValue.Empty, FieldValue.Empty, FieldValue.Empty];
            }
        }

        public bool IsFull()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (IsEmpty(i, j))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public bool IsEmpty(int x, int y)
        {
            return _board[x][y] == FieldValue.Empty;
        }

        public FieldValue GetField(int x, int y)
        {
            return _board[x][y];
        }

        public void SetField(int x, int y, FieldValue newValue)
        {
            _board[x][y] = newValue;
        }



        private struct WinningPosition
        {
            public (BoardCoordinate, BoardCoordinate, BoardCoordinate) Coordinates { get; set; }

            public WinningPosition(BoardCoordinate first, BoardCoordinate secord, BoardCoordinate third)
            {
                Coordinates = (first, secord, third);
            }
        }

        public struct BoardCoordinate
        {
            public int X { get; set; }
            public int Y { get; set; }
            public BoardCoordinate(int x, int y)
            {
                X = x;
                Y = y;
            }
        }


        public FieldValue? FindWinner()
        {
            foreach (WinningPosition position in WinningPositions)
            {
                if (CheckPosition(position, FieldValue.X))
                {
                    return FieldValue.X;
                }
                if (CheckPosition(position, FieldValue.O))
                {
                    return FieldValue.O;
                }
            }

            return null;

        }

        private bool CheckCoordinate(BoardCoordinate coordinate, FieldValue fieldValue)
        {
            return _board[coordinate.X][coordinate.Y] == fieldValue;
        }

        private bool CheckPosition(WinningPosition position, FieldValue fieldValue)
        {
            return CheckCoordinate(position.Coordinates.Item1, fieldValue)
                && CheckCoordinate(position.Coordinates.Item2, fieldValue)
                && CheckCoordinate(position.Coordinates.Item3, fieldValue);
        }

        private List<WinningPosition> WinningPositions { get; set; } =
            [
                //rzedy
                new WinningPosition(new BoardCoordinate(0,0),new BoardCoordinate(0,1), new BoardCoordinate(0,2)), // 1 rząd
                new WinningPosition(new BoardCoordinate(1,0),new BoardCoordinate(1,1), new BoardCoordinate(2,2)), // 2 rząd
                new WinningPosition(new BoardCoordinate(2,0),new BoardCoordinate(2,1), new BoardCoordinate(2,2)), // 3 rząd

                //kolumny
                new WinningPosition(new BoardCoordinate(0,0),new BoardCoordinate(1,0), new BoardCoordinate(2,0)), // 1 kolumna
                new WinningPosition(new BoardCoordinate(0,1),new BoardCoordinate(1,1), new BoardCoordinate(2,1)), // 2 kolumna
                new WinningPosition(new BoardCoordinate(0,2),new BoardCoordinate(1,2), new BoardCoordinate(2,2)), // 3 kolumna

                // skosy
                new WinningPosition(new BoardCoordinate(0,0),new BoardCoordinate(1,1), new BoardCoordinate(2,2)), // 1 skos
                new WinningPosition(new BoardCoordinate(0,2),new BoardCoordinate(1,1), new BoardCoordinate(2,0)), // 2 skos
            ];

        public List<BoardCoordinate> GetEmptyFields()
        {
            List<BoardCoordinate> result = [];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (_board[i][j] == FieldValue.Empty)
                        result.Add(new BoardCoordinate(i, j));
                }
            }
            return result;
        }

        public BoardState GetCurrentBoardState()
        {
            return (BoardState)
                _board;
        }
    }

    public enum FieldValue
    {
        Empty = 0,
        X = 1,
        O = 2
    }

    public class BoardState
    {
        private FieldValue[][] _board;
        public BoardState(FieldValue[][] board)
        {
            _board = board;
        }

        public static explicit operator BoardState(FieldValue[][] board)
        {
            return new BoardState(board);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;

                foreach (var row in _board)
                {
                    hash = hash * 31 + row.Length;

                    foreach (var cell in row)
                    {
                        hash = hash * 31 + (int)cell;
                    }
                }

                return hash;
            }
        }
        public override bool Equals(object? obj)
        {
            if (obj is not BoardState other)
                return false;

            if (_board.Length != other._board.Length)
                return false;

            for (int i = 0; i < _board.Length; i++)
            {
                if (_board[i].Length != other._board[i].Length)
                    return false;

                for (int j = 0; j < _board[i].Length; j++)
                {
                    if (_board[i][j] != other._board[i][j])
                        return false;
                }
            }

            return true;
        }
    }

    public class TicTacToeAI : Player
    {
        private const double LEARNING_RATE = 0.1F;




        private Dictionary<(BoardState, BoardCoordinate), double> QTable { get; set; } = [];

        private Stack<(BoardState, BoardCoordinate)> GameMoves = [];

        public TicTacToeAI(FieldValue field) : base(field)
        {
        }


        private Board? Board => CurrentGame?.Board;

        private Random Random { get; set; } = new();

        public bool DisableRandom { get; set;  }

        private double GetOrSetQTableValue(BoardState key, BoardCoordinate coordinate)
        {
            if (QTable.ContainsKey((key, coordinate)))
                return QTable[(key, coordinate)];

            QTable[(key, coordinate)] = 0;
            return 0;
        }

        public GameState MakeMove()
        {
            if (CurrentGame is null || Board is null)
                throw new Exception("Coś poszło nie tak");

            var currentBoardState = Board.GetCurrentBoardState();
            List<BoardCoordinate> potentialMoves = Board.GetEmptyFields();
            BoardCoordinate nextMove = new BoardCoordinate();

            var shouldMakeRandomMove = !DisableRandom && Random.NextDouble() < 0.8;
            if (shouldMakeRandomMove)
            {
                nextMove = potentialMoves[Random.Next(potentialMoves.Count)];
            }
            else
            {
                nextMove = potentialMoves.MaxBy(coordinate => GetOrSetQTableValue(currentBoardState, coordinate));
            }
            GameState gameState = CurrentGame.MakeMove(nextMove.X, nextMove.Y, this);

            int reward = 0;

            if (gameState is GameState.Ongoing)
            {
                GameMoves.Push((currentBoardState, nextMove));
            }
            else
            {
                if (gameState is GameState.Draw)
                {
                    reward = 0;
                }
                else if (gameState is GameState.WinX)
                {
                    Score++;
                    reward = Field is FieldValue.X ? 1 : -1;
                }
                else if (gameState is GameState.WinO)
                {
                    Score++;
                    reward = Field is FieldValue.O ? 1 : -1;
                }
                UpdateQTable(reward);
            }

            return gameState;
        }



        private void UpdateQTable(int reward)
        {
            while (GameMoves.Count > 0)
            {
                (BoardState state, BoardCoordinate coordinate) move = GameMoves.Pop();
                var oldValue = GetOrSetQTableValue(move.state,move.coordinate);
                QTable[(move.state, move.coordinate)] = oldValue + LEARNING_RATE * (reward - oldValue); 
            }
        }
    }

}
