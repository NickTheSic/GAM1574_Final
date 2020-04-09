using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastTask : Task
{
    public override NodeResult Execute()
    {
        RaycastHit hit;

        int mask = (int)tree.GetValue("LayerMask");

        bool canShoot = Physics.Raycast(tree.gameObject.transform.position,
            tree.gameObject.transform.forward, out hit, 20, mask);

        if (canShoot)
        {
            tree.SetValue("RayHit", hit);
            return NodeResult.SUCCESS;
        }

        return NodeResult.RUNNING;
    }

    public override void Reset()
    {
        currentChild = -1;
    }
}
