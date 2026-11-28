using System;
using System.Collections.Generic;
using System.Text;

namespace GoFish
{
    public class Card : IComparable<Card>
    {
        public Values Value { get; private set; }
        public Suits Suit { get; private set; }
        public string Name { get { return $"{Value} of {Suit}"; } }

        public int CompareTo(Card other)
        {
            return new CardComparer().Compare(this, other);
        }

        public Card(Values value, Suits suit)
        {
            Value = value;
            Suit = suit;
        }
        public override string ToString()
        {
            return Name;
        }
    }
}
