using System;
using System.Collections.Generic;


public abstract class Character
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int AttackPower { get; set; }

    public Character(string name, int health, int attackPower)
    {
        Name = name;
        Health = health;
        AttackPower = attackPower;
    }

    // атака
    public abstract void Attack(Character target);
}

public class Hero : Character
{
    public Hero(string name, int health, int attackPower)
        : base(name, health, attackPower)
    { }

    public override void Attack(Character target)
    {
        Console.WriteLine($"{Name} атакует {target.Name} с мощностью {AttackPower}.");
        target.Health -= AttackPower;
    }
}


public class Monster : Character
{
    public Monster(string name, int health, int attackPower)
        : base(name, health, attackPower)
    { }

    public override void Attack(Character target)
    {
        Console.WriteLine($"{Name} атакует {target.Name} с мощностью {AttackPower}.");
        target.Health -= AttackPower;
    }
}

// битва
public class CombatScenario
{
    public List<Character> Characters { get; set; }

    public CombatScenario()
    {
        Characters = new List<Character>();
    }

   
    public void AddCharacter(Character character)
    {
        Characters.Add(character);
    }

  
    public void StartBattle()
    {
        Random random = new Random();
        while (Characters[0].Health > 0 && Characters[1].Health > 0)
        {
            int attackerIndex = random.Next(0, Characters.Count);
            int defenderIndex = (attackerIndex + 1) % Characters.Count;
            Characters[attackerIndex].Attack(Characters[defenderIndex]);
            Console.WriteLine($"{Characters[defenderIndex].Name} осталось {Characters[defenderIndex].Health} здоровья.");
        }

        // определение победителя
        var winner = Characters[0].Health > 0 ? Characters[0] : Characters[1];
        Console.WriteLine($"{winner.Name} победил!");
    }
}


class Program
{
    static void Main(string[] args)
    {

        Hero hero = new Hero("Герой", 100, 20);
        Monster monster = new Monster("Монстр", 80, 15);

        // Создание сценария битвы
        CombatScenario scenario = new CombatScenario();
        scenario.AddCharacter(hero);
        scenario.AddCharacter(monster);

    
        scenario.StartBattle();
    }
}

