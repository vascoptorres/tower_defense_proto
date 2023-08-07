// Last edited by: Vasco
// Project: vascoptorres.Main
// File: ActionIntSO.cs
// Last edited: 07/08/2023 23:22

using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ActionIntSO", menuName = "GameSOs/Events/ActionIntSO")]
public class ActionIntSO : ScriptableObject{
    private Action<int> _action;

    public void Subscribe(Action<int> action){
        _action += action;
    }

    public void Unsubscribe(Action<int> action){
        _action -= action;
    }

    public void Raise(int value){
        _action?.Invoke(value);
    }
}