using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Not properly named now
public class PlayerTree : MonoBehaviour
{
    public BehaviorTree bt;
   // public GameObject[] waypoints;
   // public int index;
   // public float Speed;
   // public float TurnSpeed;
   // public float Accuracy;
   // public TrackManager trackMan;
   // public void Start()
   // {
   //     // create nodes
   //     Selector TreeRoot = new Selector();
   //     Sequence Patrol = new Sequence();
   //     MoveTo MoveToWP = new MoveTo();
   //     SelectNextGameObject PickNextWP = new SelectNextGameObject();
   //     PlayerChangeLane PlayerControl = new PlayerChangeLane();
   //     // create blackboard keys and initialize them with values
   //     // NOTE - SHOULD BE USING CONSTANTS
   //     //TurnSpeed = 2.0f;
   //     //Speed = 5.0f;
   //     Accuracy = 1.5f;
   //     SetValue("Waypoints", waypoints);
   //     SetValue("CurrentWaypoint", waypoints[0]);
   //     //SetValue("WaypointIndex", 0);
   //     SetValue("TimeToPause", 3.0f);
   //     SetValue("Speed", Speed);
   //     SetValue("TurnSpeed", TurnSpeed);
   //     SetValue("Accuracy", Accuracy);
   //     SetValue("Direction", 1);
   //     SetValue("TurnRequested", Turning.STRAIGHT);
   //     SetValue("Index", 0);
   //
   //     // set node parameters - connect them to the blackboardr
   //     MoveToWP.TargetName = "CurrentWaypoint";
   //     PickNextWP.ArrayKey = "Waypoints";
   //     PickNextWP.GameObjectKey = "CurrentWaypoint";
   //     PickNextWP.IndexKey = "Index";
   //     PickNextWP.DirectionKey = "Direction";
   //     // connect nodes
   //     Patrol.children.Add(MoveToWP);
   //     Patrol.children.Add(PickNextWP);
   //     Patrol.children.Add(PlayerControl);
   //     TreeRoot.children.Add(Patrol);
   //     Patrol.tree = this;
   //     TreeRoot.tree = this;
   //     MoveToWP.tree = this;
   //     PickNextWP.tree = this;
   //     PlayerControl.tree = this;
   //     root = TreeRoot;
   // }

    void Update()
    {
        //base.Update();// RunStack();

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            bt.SetValue("TurnRequested", Turning.LEFT);
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            bt.SetValue("TurnRequested", Turning.RIGHT);
        }
        else if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            bt.SetValue("TurnRequested", Turning.STRAIGHT);
        }
    }

}
