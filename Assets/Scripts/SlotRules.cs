using System;

namespace Jackpot
{
    public enum Symbol { Seven, Cherry, Bell, Bar }

    public interface ISymbolRandom { Symbol Next(); }

    // Unity's integer Range has an exclusive upper bound. Each symbol has 1/4 probability.
    public sealed class UnitySymbolRandom : ISymbolRandom
    {
        public Symbol Next() => (Symbol)UnityEngine.Random.Range(0, 4);
    }

    public static class SlotRules
    {
        public const int ReelCount = 3;
        public const int StartingCredits = 500;
        public static int Multiplier(Symbol symbol)
        {
            switch (symbol)
            {
                case Symbol.Seven: return 25;
                case Symbol.Bar: return 20;
                case Symbol.Bell: return 12;
                case Symbol.Cherry: return 7;
                default: throw new ArgumentOutOfRangeException(nameof(symbol));
            }
        }
        public static int Payout(Symbol[] outcome, int bet)
        {
            if (outcome == null || outcome.Length != ReelCount)
                throw new ArgumentException("Exactly three reel results are required.", nameof(outcome));
            if (bet <= 0) throw new ArgumentOutOfRangeException(nameof(bet));
            return outcome[0] == outcome[1] && outcome[1] == outcome[2]
                ? checked(bet * Multiplier(outcome[0])) : 0;
        }
    }

    // Pure session state: the presentation cannot change the result after a spin begins.
    public sealed class SlotSession
    {
        private readonly ISymbolRandom random;
        public int Credits { get; private set; } = SlotRules.StartingCredits;
        public int Bet { get; private set; } = 10;
        public int LastPayout { get; private set; }
        public bool IsSpinning { get; private set; }
        private Symbol[] pending;
        public SlotSession(ISymbolRandom random) { this.random = random ?? throw new ArgumentNullException(nameof(random)); }
        public bool SetBet(int bet)
        {
            if (IsSpinning || (bet != 10 && bet != 50 && bet != 100)) return false;
            Bet = bet;
            return true;
        }
        public bool TrySpin(out Symbol[] result)
        {
            result = null;
            if (IsSpinning || Credits < Bet) return false;
            pending = new Symbol[SlotRules.ReelCount];
            for (int i = 0; i < pending.Length; i++) pending[i] = random.Next();
            Credits -= Bet;
            LastPayout = 0;
            IsSpinning = true;
            result = (Symbol[])pending.Clone();
            return true;
        }
        public int CompleteSpin()
        {
            if (!IsSpinning) return 0;
            LastPayout = SlotRules.Payout(pending, Bet);
            Credits += LastPayout;
            pending = null;
            IsSpinning = false;
            return LastPayout;
        }
        public bool Reset()
        {
            if (IsSpinning) return false;
            Credits = SlotRules.StartingCredits;
            Bet = 10;
            LastPayout = 0;
            return true;
        }
    }
}
