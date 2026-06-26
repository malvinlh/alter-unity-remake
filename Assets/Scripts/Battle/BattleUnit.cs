using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleUnit : MonoBehaviour
{
    [SerializeField] EntityBase _base;
    [SerializeField] int level;
    // [SerializeField] bool isPlayerUnit;

    public EntityBattle EntityBattle { get; set; }
    public void Setup()
    {
        EntityBattle = new EntityBattle(_base, level);
        GetComponent<Image>().sprite = EntityBattle.Base.Sprite;
    }
}
