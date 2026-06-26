using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EntityHUD : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] HPBar hpBar;
    [SerializeField] MPBar mpBar;


    public void SetData(EntityBattle entityBattle)
    {
        nameText.text = entityBattle.Base.Name;
        hpBar.SetHP((float)entityBattle.HP / entityBattle.MaxHP);  
        mpBar.SetMP((float)entityBattle.MP / entityBattle.MaxMP);
    }
}
