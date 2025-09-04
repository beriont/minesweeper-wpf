using MineSweeperGame.Persistence;
using System;
using System.Threading.Tasks;
using System.Xml;

namespace MineSweeperGame.Model
{
    public interface IMineSweeperModel
    {
        public Player CurrentPlayer { get; }

        public Int32 UncoveredFieldCount { get; }

        public Int32 BombCount { get; }

        public Int32 TableSize { get; }

        public (Boolean, Int32) this[Int32 x, Int32 y] { get; }

        public event EventHandler? GameStarted;
        public event EventHandler<GameWonEventArgs>? GameWon;
        public event EventHandler? GameOver;
        public event EventHandler<FieldChangedEventArgs>? FieldChanged;
        public event EventHandler? LoadSizeChanged;

        void NewGame();
        void StepGame(Int32 x, Int32 y);
        Task LoadGameAsync(String path);
        Task SaveGameAsync(String path);
        void ChangeSize(Int32 size);
    }
}
