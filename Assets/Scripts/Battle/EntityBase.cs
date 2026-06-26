using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Entity", menuName = "Entity/Create New Entity")]
public class EntityBase : ScriptableObject
{
    [SerializeField] string entityName;
    [SerializeField] Sprite sprite;
    [SerializeField] EntityElement element;

    [TextArea]
    [SerializeField] string description;
    
    // Base Stats
    [SerializeField] int maxHP;
    [SerializeField] int maxMP;
    [SerializeField] int strength;
    [SerializeField] int defense;

    [SerializeField] List<LearnableMove> learnableMoves;

    public string Name
    {
        get { return entityName; }
    
    }

    public Sprite Sprite
    {
        get { return sprite; }
    }

    public EntityElement Element
    {
        get { return element; }
    }

    public string Description
    {
        get { return description; }
    }

    public int MaxHP
    {
        get { return maxHP; }
    }

    public int MaxMP
    {
        get { return maxMP; }
    }

    public int Strength
    {
        get { return strength; }
    }

    public int Defense
    {
        get { return defense; }
    }

    public List<LearnableMove> LearnableMoves
    {
        get { return learnableMoves; }
    }
}

[System.Serializable]
public class LearnableMove
{
    [SerializeField] MoveBase moveBase;
    [SerializeField] int level;

    public MoveBase Base
    {
        get { return moveBase; }
    }

    public int Level
    {
        get { return level; }
    }
}

public enum EntityElement
{
    None,
    Physical,
    Fire,
    Water,
    Wind,
    Earth,
    Ice,
    Light,
    Dark
}