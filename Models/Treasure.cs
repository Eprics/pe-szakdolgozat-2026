using System;

namespace GoblinApp.Models;

public class Treasure : Collectible
{
    public int Value { get; }

    public Treasure(int value)
    {
        Value = value;
    }

    public override void OnCollect(Goblin goblin)
    {
        goblin.AddScore(Value);
    }
}