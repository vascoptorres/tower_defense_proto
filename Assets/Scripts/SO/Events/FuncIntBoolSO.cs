// Last edited by: Vasco
// Project: vascoptorres.Main
// File: FuncIntBoolSO.cs
// Last edited: 07/08/2023 23:22

using System;
using UnityEngine;

[CreateAssetMenu(fileName = "FuncIntBoolSO", menuName = "GameSOs/Events/FuncIntBoolSO")]
public class FuncIntBoolSO : ScriptableObject{
    private Func<int, bool> _func;

    public void Subscribe(Func<int, bool> func){
        if (_func == null)
            _func += func;
        else Debug.LogError("Can't subscribe because this delegate already has a subscriber");
    }

    public void Unsubscribe(Func<int, bool> func){
        _func -= func;
    }

    public bool Raise(int value){
        return _func?.Invoke(value) ?? false;
    }
}