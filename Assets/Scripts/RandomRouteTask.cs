using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomRouteTask : Task
{
    public MovementTree mt;
    // Start is called before the first frame update
    public override NodeResult Execute()
    {
        int r = Random.Range(0, 3);
        Debug.Log(tree.gameObject.name + " picked" + r.ToString());
        Turning t = (Turning)r;

        mt.SetValue("TurnRequested", t);

        return NodeResult.SUCCESS;
    }
}
