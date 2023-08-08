// Last edited by: Vasco
// Project: vascoptorres.Main
// File: PlayerController.cs
// Last edited: 08/08/2023 20:22

using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerController : MonoBehaviour{
    [Title("Details")]
    public PlayerDetailsSO PlayerDetails;

    [Title("Events")]
    public FuncIntBoolSO CheckGoldEvent;

    public FuncIntBoolSO RemoveGoldEvent;

    public ActionIntSO AddGoldEvent;

    public ActionIntSO RemoveHpEvent;

    public ActionNullSO GameOverEvent;

    public void OnEnable(){
        PlayerDetails.Gold = 300;
        PlayerDetails.Hp = 20;
        CheckGoldEvent.Subscribe(CheckGold);
        RemoveGoldEvent.Subscribe(RemoveGold);
        RemoveHpEvent.Subscribe(RemoveHp);
        AddGoldEvent.Subscribe(AddGold);
    }

    public void OnDisable(){
        CheckGoldEvent.Unsubscribe(CheckGold);
        RemoveGoldEvent.Unsubscribe(RemoveGold);
        RemoveHpEvent.Unsubscribe(RemoveHp);
        AddGoldEvent.Unsubscribe(AddGold);
    }

    private void AddGold(int value){
        PlayerDetails.Gold += value;
    }

    private void RemoveHp(int hp){
        PlayerDetails.Hp -= hp;
        if (PlayerDetails.Hp <= 0){
            GameOverEvent.Raise();
        }
    }

    private bool CheckGold(int cost){
        return PlayerDetails.Gold >= cost;
    }

    private bool RemoveGold(int cost){
        return PlayerDetails.RemoveGold(cost);
    }
}