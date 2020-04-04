using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootTask : Task
{
    public override NodeResult Execute()
    {
        Renderer r = this.tree.gameObject.GetComponent<Renderer>();
        Color c = new Color();

        c.r = Random.Range(0, 255);
        c.b = Random.Range(0, 255);
        c.g = Random.Range(0, 1);
        c.a = Random.Range(0.5f, 1);

        r.material.color = c;

        return NodeResult.SUCCESS;
    }


    public override void Reset()
    {
        currentChild = -1;
    }
}
