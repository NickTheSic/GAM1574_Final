using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootTask : Task
{
    public override NodeResult Execute()
    {
        if (1 == 1)
        {
            //Shoot ball here
            return NodeResult.SUCCESS;
        }

        return NodeResult.FAILURE;
    }


    public override void Reset()
    {
        currentChild = -1;
    }
}
