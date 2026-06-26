using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleSystem : MonoBehaviour
{
    [SerializeField] BattleUnit playerUnit;
    [SerializeField] EntityHUD playerHUD;
    [SerializeField] BattleUnit enemyUnit;
    [SerializeField] EntityHUD enemyHUD;

    private void Start()
    {
        SetupBattle();
    }

    public void SetupBattle()
    {
        playerUnit.Setup();
        enemyUnit.Setup();
        playerHUD.SetData(playerUnit.EntityBattle);
        enemyHUD.SetData(enemyUnit.EntityBattle);
    }
}