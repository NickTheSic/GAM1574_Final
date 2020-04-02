using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastTask : Task
{
    public override NodeResult Execute()
    {
        if (Random.Range(0,100) < 50)
            //TODO Change this
        {
            return NodeResult.SUCCESS;
        }

        return NodeResult.FAILURE;
    }

    public override void Reset()
    {
        currentChild = -1;
    }
}
