using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTree : BehaviorTree
{
    public GameObject[] waypoints;
    public int index;
    public float Speed;
    public float TurnSpeed;
    public float Accuracy;
    public TrackManager trackMan;
    public void Start()
    {
        // create nodes
        Selector TreeRoot = new Selector();
        Sequence Patrol = new Sequence();
        MoveTo MoveToWP = new MoveTo();
        SelectNextGameObject PickNextWP = new SelectNextGameObject();
        PlayerChangeLane PlayerControl = new PlayerChangeLane();
        // create blackboard keys and initialize them with values
        // NOTE - SHOULD BE USING CONSTANTS
        //TurnSpeed = 2.0f;
        //Speed = 5.0f;
        Accuracy = 1.5f;
        SetValue("Waypoints", waypoints);
        SetValue("CurrentWaypoint", waypoints[0]);
        SetValue("WaypointIndex", 0);
        SetValue("TimeToPause", 3.0f);
        SetValue("Speed", Speed);
        SetValue("TurnSpeed", TurnSpeed);
        SetValue("Accuracy", Accuracy);
        SetValue("Direction", Turning.STRAIGHT);
        SetValue("TurnRequested", Turning.STRAIGHT);
        SetValue("Index", 0);
        SetValue("TrackIndex", 0);
        SetValue("TrackManager", GameObject.FindObjectOfType<TrackManager>());
        // set node parameters - connect them to the blackboard
        MoveToWP.TargetName = "CurrentWaypoint";
        PickNextWP.ArrayKey = "Waypoints";
        PickNextWP.GameObjectKey = "CurrentWaypoint";
        PickNextWP.IndexKey = "WaypointIndex";
        PickNextWP.DirectionKey = "Direction";
        // connect nodes
        Patrol.children.Add(MoveToWP);
        Patrol.children.Add(PickNextWP);
        Patrol.children.Add(PlayerControl);
        TreeRoot.children.Add(Patrol);
        Patrol.tree = this;
        TreeRoot.tree = this;
        MoveToWP.tree = this;
        PickNextWP.tree = this;
        PlayerControl.tree = this;
        root = TreeRoot;
    }

    public override void Update()
    {
        RunStack();

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            SetValue("TurnRequested", Turning.LEFT);
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            SetValue("TurnRequested", Turning.RIGHT);
        }
        else if (Input.GetKey(KeyCode.Space))
        {
            SetValue("TurnRequested", Turning.STRAIGHT);
        }
    }

}
