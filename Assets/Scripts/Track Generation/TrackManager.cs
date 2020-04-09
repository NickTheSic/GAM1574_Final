using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrackManager : MonoBehaviour {
    public Catmul[] splines;
    public GameObject splinePrefab;
    public GameObject[] swarmleaderPrefab;
    public GameObject[] boidPrefabs;
    public GameObject boomPrefab;
    public string[][] maskNames;
    public int splineNum = 5;

	// Use this for initialization
	void Start () {
        maskNames = new string[5][];

        maskNames[0] = new string[] { "flock1", "flock2", "flock3", "flock4" };
        maskNames[1] = new string[] { "flock0", "flock2", "flock3", "flock4" };
        maskNames[2] = new string[] { "flock0", "flock1", "flock3", "flock4" };
        maskNames[3] = new string[] { "flock0", "flock1", "flock2", "flock4" };
        maskNames[4] = new string[] { "flock0", "flock1", "flock2", "flock3" };

        splines = new Catmul[splineNum]; // TODO - change
        splines[0] = Instantiate(splinePrefab, new Vector3(0, 0, 0), Quaternion.identity).GetComponent<Catmul>();
        splines[1] = Instantiate(splinePrefab, new Vector3(30, 0, 30), Quaternion.identity).GetComponent<Catmul>();
        splines[2] = Instantiate(splinePrefab, new Vector3(-30, 0, 30), Quaternion.identity).GetComponent<Catmul>();
        splines[3] = Instantiate(splinePrefab, new Vector3(-30, 0, -30), Quaternion.identity).GetComponent<Catmul>();
        splines[4] = Instantiate(splinePrefab, new Vector3(30, 0, -30), Quaternion.identity).GetComponent<Catmul>();
        // TODO add code here

        for (int i = 0; i < splineNum; i++) // TO DO - change code
        {
            splines[i].GenerateSpline();
        }

        //GameObject[] waypointsIGuess = GameObject.FindGameObjectsWithTag("Track");
        // spawn the flocks on the tracks.  Track 0 is where the player begins.
        for (int i = 0; i < splineNum; i++) // TO DO CHANGE CODE 
        {
            // TO DO - Spawn the swarm leader
            // TODO - Get the follow track script, and tell it about the track manager (so it can find more tracks), and the spline.
            // make sure to set the mask on the flock, and to say which is the player. 

            GameObject go = Instantiate(swarmleaderPrefab[i], splines[i].points[0], Quaternion.identity);

            Flock goFlock = go.AddComponent<Flock>();
            goFlock.boidPrefab = boidPrefabs[i];
            goFlock.target = go;
            goFlock.mask = maskNames[i];
            goFlock.boom = boomPrefab;
            goFlock.speed = 4.0f;
            goFlock.turnspeed = 120.0f;

            if (i == 0)
            {
                goFlock.player = true;
                PlayerTree pt = go.AddComponent<PlayerTree>();
                pt.waypoints = splines[i].sp;
                pt.Speed = goFlock.speed * 0.8f;
                pt.TurnSpeed = goFlock.turnspeed;
                pt.SetValue("TrackIndex", i);
                pt.SetValue("TrackManager", this);
                //pt.SetValue("LayerMask", i);
                continue;
            }
            else
            {
                //Make AI
                goFlock.player = false;
                AITree at = go.AddComponent<AITree>();
                at.waypoints = splines[i].sp;
                at.Speed = goFlock.speed * 0.8f;
                at.TurnSpeed = goFlock.turnspeed;
                at.SetValue("TrackIndex", i);
                at.SetValue("TrackManager", this);
                //at.SetValue("LayerMask", i);
            }
        }
	}
	
	// Update is called once per frame
	void Update () 
    {
		
	}
}
