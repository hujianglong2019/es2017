using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessAction
{
    protected EMMobaWarChessRole _role;

    public EMMobaWarChessAction(EMMobaWarChessRole role)
    {
        _role = role;
    }

    public virtual void OnStart()
    {
        DebugManager.Log(_role._player.GetPlayerName() + " Action " + this.ToString());
    }

    public virtual bool OnExecute()
    {
        return false;
    }

    public virtual void OnEnd()
    {

    }
}
