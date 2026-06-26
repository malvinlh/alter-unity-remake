using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityBattle
{
    public EntityBase Base { get; set; }
    public int Level { get; set; }

    public int HP { get; set; }
    public int MP { get; set; }

    public List<MoveBattle> Moves { get; set; }

    public EntityBattle (EntityBase eBase, int eLevel)
    {
        Base = eBase;
        Level = eLevel;
        HP = MaxHP;
        MP = MaxMP;

        // Generate Moves
        Moves = new List<MoveBattle>();
        foreach (var move in Base.LearnableMoves)
        {
            if (move.Level <= Level)
            {
                Moves.Add(new MoveBattle(move.Base));
            }

            if (Moves.Count >= 4)
            {
                break;
            }
        }
    }

    public int Attack 
    {
        get { return Mathf.FloorToInt(Base.Strength * Level / 100f) + 5; }
    }

    public int Defense
    {
        get { return Mathf.FloorToInt(Base.Defense * Level / 100f) + 5; }
    }

    public int MaxHP
    {
        get { return Mathf.FloorToInt(Base.MaxHP * Level / 100f) + 10; }
    }

    public int MaxMP
    {
        get { return Mathf.FloorToInt(Base.MaxMP * Level / 100f) + 10; }
    }
}