using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AITree : BehaviorTree
{
    public MovementTree bt;
    
    ////construct the actual tree
    void Start()
    {
        // create nodes
        Selector TreeRoot = new Selector();
        Sequence Patrol = new Sequence();
        Wait Pause = new Wait();
        RandomRouteTask rrt = new RandomRouteTask();
        // create blackboard keys and initialize them with values
        Pause.TimeToWait = 0.1f;
        Pause.TimeToWaitKey = "Time";
        SetValue("Time", Pause.TimeToWait);
        // set node parameters - connect them to the blackboard
        rrt.mt = bt;
        // connect nodes
        Patrol.children.Add(Pause);
        Patrol.children.Add(rrt);
        TreeRoot.children.Add(Patrol);
        Patrol.tree = this;
        TreeRoot.tree = this;
        Pause.tree = this;
        rrt.tree = this;
        root = TreeRoot;
    
    }

}
