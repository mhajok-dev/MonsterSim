# MonsterSim — Monster Fight Simulator

A turn-based monster fight simulator built as a C# console application. Two monsters battle each other step by step, with ASCII art, colored HP bars, attack logging, and unique special abilities.

---

## Features

- Choose 2 of 5 monsters to fight each other
- Turn-based combat with initiative system and coinflip tie-breaker
- ASCII art for each monster, rendered side by side in color
- HP bar with color gradient (green → yellow → red)
- Colored attack log and skill log
- 3 unique special abilities implemented via polymorphism
- Play Again loop after each fight

---

## Monsters & Roles

| Monster | Role | HP | Atk | Def | Special Ability |
|---------|------|----|-----|-----|-----------------|
| Orc | Tank | 20–50 | 13 | 5 | — |
| Troll | Sustain Tank | 20–50 | 10 | 4 | Regenerates 3 HP each turn |
| Goblin | Glass Cannon | 20–50 | 12 | 3 | — |
| Dragon | High Damage | 20–50 | 15 | 3 | 20% chance to strike twice |
| Vampire | Lifesteal | 20–50 | 16 | 3 | Heals 50% of damage dealt |

---

## Project Structure

```
MonsterSim/
├── GameManager.cs       # Entry point — coordinates the game flow
├── BattleEngine.cs      # Combat logic (turn execution, initiative, display)
├── ConsoleUI.cs         # All console input/output
├── MonsterFactory.cs    # Creates monster instances
└── Monsters/
    ├── MonsterBase.cs   # Abstract base class
    ├── MonsterID.cs     # Enum for monster types
    ├── Orc.cs
    ├── Goblin.cs
    ├── Troll.cs
    ├── Vampire.cs
    └── Dragon.cs
```

Each class has exactly one responsibility — this follows the **Single Responsibility Principle (SRP)**.

---

## OOP Concepts

### Abstract base class & inheritance

All monsters inherit from `MonsterBase`, which defines shared stats and behavior. `MonsterBase` is abstract so it can never be instantiated directly — only concrete monsters can.

```csharp
public abstract class MonsterBase
{
    public int HP { get; protected set; }
    public int Atk { get; protected set; }
    public int Def { get; protected set; }
    public int Init { get; protected set; }
    public bool IsDead { get; protected set; }
    public abstract ConsoleColor MonsterColor { get; }

    public virtual string? OnAttack(int damage) { return null; }
    public virtual string? OnTurnEnd() { return null; }
    public virtual int Attack() => Random.Shared.Next(Math.Max(1, Atk - 2), Atk + 3);
}
```

### Polymorphism via virtual/override

Each monster with a special ability overrides the relevant virtual method. The `BattleEngine` calls `OnAttack()` and `OnTurnEnd()` on every monster — without knowing which monster it is. Each monster responds with its own logic.

**Troll** — regenerates HP at the end of each turn:
```csharp
public override string? OnTurnEnd()
{
    if (!IsDead)
    {
        int hpBefore = HP;
        HP = Math.Min(MaxHP, HP + 3);
        return $"regenerates 3 HP! ({hpBefore} → {HP})";
    }
    return null;
}
```

**Vampire** — heals 50% of damage dealt on attack:
```csharp
public override string? OnAttack(int dmg)
{
    int heal = dmg / 2;
    HP = Math.Min(MaxHP, HP + heal);
    return $"lifesteals {heal} HP! ({HP - heal} → {HP})";
}
```

**Dragon** — 20% chance to strike twice:
```csharp
private bool _doubleAttack;

public override int Attack()
{
    int baseDmg = Random.Shared.Next(Math.Max(1, Atk - 2), Atk + 3);
    _doubleAttack = Random.Shared.Next(100) < 20;
    return _doubleAttack ? baseDmg * 2 : baseDmg;
}

public override string? OnAttack(int dmg)
{
    return _doubleAttack ? "strikes TWICE!" : null;
}
```

---

## Architecture & Refactoring Decisions

### Separation of Concerns

The original version had all logic in a single `GameManager` class — UI output, combat logic, monster creation, and game flow were all mixed together. This violates the **Single Responsibility Principle**.

After refactoring, each class has exactly one job:

| Class | Responsibility |
|-------|---------------|
| `GameManager` | Game flow only — 37 lines |
| `BattleEngine` | Combat logic — turn execution, initiative |
| `ConsoleUI` | All console input and output |
| `MonsterFactory` | Creating monster instances |

`GameManager.Main()` now reads almost like plain English:

```csharp
public static void Main()
{
    Console.Title = "Monsterfight-Simulator";
    Console.CursorVisible = false;
    Console.OutputEncoding = System.Text.Encoding.Unicode;

    do
    {
        Console.Clear();
        ConsoleUI.PrintTitleScreen();

        MonsterBase monsterA, monsterB;
        do
        {
            monsterA = ConsoleUI.ChooseMonster("first");
            monsterB = ConsoleUI.ChooseMonster("second");
            if (monsterA.ID == monsterB.ID)
                ConsoleUI.PrintSameRaceError();
        } while (monsterA.ID == monsterB.ID);

        (MonsterBase firstFighter, MonsterBase secondFighter) = BattleEngine.DetermineOrder(monsterA, monsterB);
        BattleEngine.MonsterFight(firstFighter, secondFighter);
        ConsoleUI.PrintEndScreen(firstFighter, secondFighter);

    } while (ConsoleUI.AskPlayAgain());
}
```

### DRY — Don't Repeat Yourself

The original `MonsterFight()` had the same turn logic written twice — once for each fighter. This was extracted into `ExecuteTurn()`, so any change only needs to be made in one place.

```csharp
do
{
    ExecuteTurn(firstFighter, secondFighter);
    if (secondFighter.IsDead) break;

    ExecuteTurn(secondFighter, firstFighter);
    Console.Clear();

} while (!firstFighter.IsDead && !secondFighter.IsDead);
```

### Avoiding type checks (is Dragon)

An earlier version had `if (fighter is Dragon d && d.DoubleAttack)` directly inside `BattleEngine` to log the Dragon's double attack. This is a **polymorphism violation** — the engine should not need to know about specific monster types.

The fix: `Dragon` overrides `OnAttack()` and returns the log message itself. The engine treats all monsters identically.

### MonsterFactory with switch expression

`CreateMonster()` uses the modern C# switch expression instead of a classic switch statement:

```csharp
public static MonsterBase CreateMonster(MonsterID monsterID)
{
    return monsterID switch
    {
        MonsterID.Orc     => new Orc(),
        MonsterID.Goblin  => new Goblin(),
        MonsterID.Troll   => new Troll(),
        MonsterID.Dragon  => new Dragon(),
        MonsterID.Vampire => new Vampire(),
        _                 => new Orc()
    };
}
```

---

## Screenshots

### Title Screen
![Title Screen](MonsterSim/screenshots/TitleScreen.png)

### Monster Selection
![Monster Selection](MonsterSim/screenshots/MonsterSelection.png)

### Battle Screen
![Battle Screen](MonsterSim/screenshots/BattleScreen.png)

### End Screen
![End Screen](MonsterSim/screenshots/EndScreen.png)

---

## Tech Stack

- **Language:** C# (.NET 8)
- **Type:** Console Application
- **IDE:** Visual Studio
