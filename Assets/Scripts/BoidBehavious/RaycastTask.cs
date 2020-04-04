using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastTask : Task
{
    public override NodeResult Execute()
    {
        RaycastHit hit;

        bool canShoot = Physics.Raycast(tree.gameObject.transform.position,
            tree.gameObject.transform.forward,
            5);

        if (canShoot)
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
