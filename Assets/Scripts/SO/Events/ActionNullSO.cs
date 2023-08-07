// Last edited by: Vasco
// Project: vascoptorres.Main
// File: ActionNullSO.cs
// Created: 07/08/2023 09:43
// Last edited: 07/08/2023 09:55

using System;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "ActionNullSO", menuName = "GameSOs/Events/ActionNullSO")]
public class ActionNullSO : ScriptableObject{
    private Action _action;

    public void Subscribe(Action action){
        _action += action;
    }

    public void Unsubscribe(Action action){
        _action -= action;
    }

    public void Raise(){
        _action?.Invoke();
    }
}