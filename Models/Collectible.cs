using System;

namespace GoblinApp.Models;

public abstract class Collectible
{
    public abstract void OnCollect(Goblin goblin);
}
