using System;
using System.Collections.Generic;

namespace InterviewTasks.Theory.Boosters
{
    public interface IWallet
    {
        int GetCount(string itemId);
        void Spend(string itemId, int amount);
    }

    public sealed class BoardState
    {
        public readonly List<int> History = new List<int>();
        public bool HasMoves;
        public int HintsShown;
        public bool IsTutorial;
    }

    public abstract class BoosterBase
    {
        private readonly IWallet _wallet;

        public abstract string Id { get; }
        protected bool ChargeAfterUse { get; set; }
        protected bool IsFreeOnTutorial { get; set; }

        protected BoosterBase(IWallet wallet)
        {
            _wallet = wallet;
        }

        public bool TryUse(BoardState board)
        {
            int count = _wallet.GetCount(Id);
            bool isFree = IsFreeOnTutorial == true && board.IsTutorial == true;

            if (count <= 0 && isFree == false)
            {
                return false;
            }

            if (ChargeAfterUse == false)
            {
                _wallet.Spend(Id, 1);
            }

            bool isApplied = Apply(board);

            if (ChargeAfterUse == true && isApplied == true)
            {
                _wallet.Spend(Id, 1);
            }

            return isApplied;
        }

        protected abstract bool Apply(BoardState board);
    }

    public class HintBooster : BoosterBase
    {
        public override string Id => "hint";

        public HintBooster(IWallet wallet) : base(wallet)
        {
        }

        protected override bool Apply(BoardState board)
        {
            if (board.HasMoves == false)
            {
                return false;
            }

            board.HintsShown++;
            return true;
        }
    }

    public sealed class TutorialHintBooster : HintBooster
    {
        public TutorialHintBooster(IWallet wallet) : base(wallet)
        {
            IsFreeOnTutorial = true;
        }
    }

    public sealed class EyeBooster : BoosterBase
    {
        public override string Id => "eye";

        public EyeBooster(IWallet wallet) : base(wallet)
        {
            ChargeAfterUse = true;
        }

        protected override bool Apply(BoardState board)
        {
            return board.HasMoves;
        }
    }

    public sealed class UndoBooster : BoosterBase
    {
        public override string Id => "undo";

        public UndoBooster(IWallet wallet) : base(wallet)
        {
        }

        protected override bool Apply(BoardState board)
        {
            if (board.History.Count == 0)
            {
                throw new InvalidOperationException("Nothing to undo");
            }

            board.History.RemoveAt(board.History.Count - 1);
            return true;
        }
    }
}
