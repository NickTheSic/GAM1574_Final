using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageBoid : Task
{
    // Start is called before the first frame update
    public override NodeResult Execute()
    {
        RaycastHit hit = (RaycastHit)tree.GetValue("RayHit");

        if (hit.collider.gameObject != null)
        {
            Boid hitBoid = hit.collider.gameObject.GetComponent<Boid>();
            if (hitBoid != null)
            {
                hitBoid.speed *= 1.2f;
                hitBoid.turnspeed *= 0.9f;
            }
        }
        return NodeResult.SUCCESS;
    }

    // Update is called once per frame
    public override void Reset()
    {
        
    }
}
