using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastTask : Task
{
    public override NodeResult Execute()
    {
        if (Random.Range(0,100) < 10)
            //TODO Change this
        {
            //this.tree.gameObject.GetComponent<Renderer>();
            return NodeResult.SUCCESS;
        }

        return NodeResult.FAILURE;
    }

    public override void Reset()
    {
        currentChild = -1;
    }
}
