using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoidTree : BehaviorTree
{
    // Start is called before the first frame update
    void Start()
    {
        Selector TreeRoot = new Selector();
        Sequence Routine = new Sequence();
        RaycastTask Raycast = new RaycastTask();
        ShootTask Shoot = new ShootTask();
        DamageBoid Damage = new DamageBoid();

        SetValue("RayHit", new RaycastHit());

        Routine.children.Add(Raycast);
        Routine.children.Add(Shoot);
        Routine.children.Add(Damage);
        TreeRoot.children.Add(Routine);
        Raycast.tree = this;
        TreeRoot.tree = this;
        Shoot.tree = this;
        Routine.tree = this;

        root = TreeRoot;
    }

   // //// Update is called once per frame
   // public override void Update()
   // {
   //     RunStack();
   // }
}
