using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessActionEnd : EMMobaWarChessAction
{
    public EMMobaWarChessActionEnd(EMMobaWarChessRole role) : base(role)
    {
        _role = role;
    }

    public override void OnStart()
    {
        base.OnStart();
    }

    public override bool OnExecute()
    {
        return true;
    }

    public override void OnEnd()
    {
        _role.FinishAction();
    }
}
