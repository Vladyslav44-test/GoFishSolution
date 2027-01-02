using System;
using System.Collections.Generic;
using System.Text;

namespace GoFish
{
    public class Card : IComparable<Card>
    {
        public Values Value { get; private set; }
        public Suits Suit { get; private set; }
        public string Name { get
            {
                if (((int)Value > 1) && ((int)Value < 11)) return $"{(int)Value} of {Suit}";
                else return $"{Value} of {Suit}";
            } }

        public int CompareTo(Card other)
        {
            return new CardComparer().Compare(this, other);
        }

        public Card(Values value, Suits suit)
        {
            Value = value;
            Suit = suit;
        }
        public override string ToString() => Name;
    }
}
