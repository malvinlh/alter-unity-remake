using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameState { FreeRoam, Transition, Battle }
public class GameController : MonoBehaviour
{
    [SerializeField] PlayerMapController playerController;
    [SerializeField] EnemyMap enemyMap;
    [SerializeField] BattleHandler battleHandler;
    [SerializeField] Camera worldCamera;
    //[SerializeField] Camera transitionCamera;
    //[SerializeField] Transition transitionCamera;
    GameState state;

    // public void TransitionState()
    // {
    //     state = GameState.Transition;
    //     transitionCamera.gameObject.SetActive(true);
    //     worldCamera.gameObject.SetActive(false);
    //     StartBattle();
    // }

    public void StartBattle()
    {
        state = GameState.Battle;
        battleHandler.gameObject.SetActive(true);
        //transitionCamera.gameObject.SetActive(false);
        worldCamera.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (state == GameState.FreeRoam)
        {
            playerController.HandleUpdate();
            //enemyMap.HandleUpdate();
        }
        else if (state == GameState.Battle)
        {
            battleHandler.HandleUpdate();
        }
    }
}
