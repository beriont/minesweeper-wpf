using System;

namespace MineSweeperGame.Persistence
{
    public class MineSweeperDataException : Exception
    {
        public MineSweeperDataException(String message) : base(message) { }
    }
}
