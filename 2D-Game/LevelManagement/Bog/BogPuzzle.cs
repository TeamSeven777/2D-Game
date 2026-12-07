using System.Collections.Generic;

namespace _2D_Game
{
    public enum BogMoveResult { InProgress, WrongTurn, Solved }

    /// <summary>
    /// The correct pathway through the bog and the player's attempts at it
    /// </summary>
    public class BogPuzzle
    {
        private readonly List<Direction> correctSequence; //the correct pathway to solve the bog
        private readonly List<Direction> playerSequence = new(); //the recorded pathway of player; resets when wrong direction is taken
        private readonly int incorrectDamageThreshold;
        private int incorrectCount = 0;

        public bool Solved { get; private set; } = false;
        public bool ShouldDamagePlayer => incorrectCount >= incorrectDamageThreshold; //take damage for each fail after threshold reached

        public BogPuzzle(IEnumerable<Direction> correctSequence, int incorrectDamageThreshold = 5)
        {
            this.correctSequence = new List<Direction>(correctSequence);
            this.incorrectDamageThreshold = incorrectDamageThreshold;
        }

        /// <summary>
        /// Adds the direction the player took and checks if they solved it or took a wrong turn
        /// </summary>
        public BogMoveResult RecordMove(Direction direction)
        {
            if (Solved) return BogMoveResult.Solved;

            playerSequence.Add(direction);
            int count = playerSequence.Count;
            int target = correctSequence.Count;

            bool wrongTurn = (count < target && playerSequence[count - 1] != correctSequence[count - 1]) || count > target;
            if (wrongTurn)
            {
                playerSequence.Clear(); //restart player sequence if they take a wrong turn.
                incorrectCount++;
                return BogMoveResult.WrongTurn;
            }
            if (count == target && playerSequence[count - 1] == correctSequence[count - 1])
            {
                Solved = true;
                return BogMoveResult.Solved;
            }
            return BogMoveResult.InProgress;
        }
    }
}
