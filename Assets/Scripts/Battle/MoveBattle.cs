using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveBattle
{
    public MoveBase Base { get; set; }
    public int PP { get; set; }

    public MoveBattle(MoveBase eBase)
    {
        Base = eBase;
        PP = eBase.PP;
    }
}