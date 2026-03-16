using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public abstract class CharacterAction
{
    public abstract void Action();
}

[Serializable]
class ChAction1 : CharacterAction
{
    public override void Action() { Debug.Log("action 1"); }
}
[Serializable]
class ChAction2 : CharacterAction
{
    public override void Action() { Debug.Log("action 2"); }
}
