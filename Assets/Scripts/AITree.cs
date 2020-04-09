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
        PlayerChangeLane PlayerControl = new PlayerChangeLane();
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
        SetValue("Direction", 1);
        SetValue("TurnRequested", Turning.STRAIGHT);
        SetValue("Index", 0);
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
        Patrol.children.Add(PlayerControl);
        TreeRoot.children.Add(Patrol);
        Patrol.tree = this;
        TreeRoot.tree = this;
        MoveToWP.tree = this;
        //Pause.tree = this;
        PickNextWP.tree = this;
        root = TreeRoot;

    }

    public override void Update()
    {
        base.Update();

        int r = Random.Range(0, 3);

        Turning t = (Turning)r;

        SetValue("TurnRequested", t);

    }

}
