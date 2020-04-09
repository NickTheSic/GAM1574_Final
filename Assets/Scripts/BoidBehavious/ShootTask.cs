using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootTask : Task
{
    public override NodeResult Execute()
    {
        LineRenderer l = this.tree.gameObject.GetComponent<LineRenderer>();

        l.positionCount = 2;
        l.SetPosition(0, tree.gameObject.transform.position);
        RaycastHit hit = (RaycastHit)tree.GetValue("RayHit");

        l.SetPosition(1, hit.point);

        return NodeResult.SUCCESS;
    }


    public override void Reset()
    {
        currentChild = -1;
    }
}
