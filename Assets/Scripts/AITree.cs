using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AITree : BehaviorTree
{
    public GameObject[] waypoints;
    public int index;
    public float Speed;
    public float TurnSpeed;
    public float Accuracy;
    //construct the actual tree
    void Start()
    {

        // create nodes
        Selector TreeRoot = new Selector();
        Sequence Patrol = new Sequence();
        MoveTo MoveToWP = new MoveTo();
        //Wait Pause = new Wait();
        SelectNextGameObject PickNextWP = new SelectNextGameObject();
        // create blackboard keys and initialize them with values
        //TurnSpeed = 2.0f;
        //Speed = 5.0f;
        Accuracy = 1.5f;
        // NOTE - SHOULD BE USING CONSTANTS
        SetValue("Waypoints", waypoints);
        SetValue("CurrentWaypoint", waypoints[0]);
        SetValue("WaypointIndex", 0);
        SetValue("TimeToPause", 0.5f);
        SetValue("Speed", Speed);
        SetValue("TurnSpeed", TurnSpeed);
        SetValue("Accuracy", Accuracy);
        SetValue("Direction", Turning.STRAIGHT);
        // set node parameters - connect them to the blackboard
        MoveToWP.TargetName = "CurrentWaypoint";
        //Pause.TimeToWaitKey = "TimeToPause";
        PickNextWP.ArrayKey = "Waypoints";
        PickNextWP.GameObjectKey = "CurrentWaypoint";
        PickNextWP.IndexKey = "WaypointIndex";
        PickNextWP.DirectionKey = "Direction";
        // connect nodes
        Patrol.children.Add(MoveToWP);
        //Patrol.children.Add(Pause);
        Patrol.children.Add(PickNextWP);
        TreeRoot.children.Add(Patrol);
        Patrol.tree = this;
        TreeRoot.tree = this;
        MoveToWP.tree = this;
        //Pause.tree = this;
        PickNextWP.tree = this;
        root = TreeRoot;

    }
}
