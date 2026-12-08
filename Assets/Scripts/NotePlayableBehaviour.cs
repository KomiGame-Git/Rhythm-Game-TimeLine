using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

// A behaviour that is attached to a playable
public class NotePlayableBehaviour : PlayableBehaviour
{
    public NoteType noteType;
    private GameManager gameManager;
    private GameObject notePrefab;
    private GameObject lanePrefab;
    private Transform startPos;
    private Transform endPos;

    private GameObject note;
    private GameObject lane;

    public float d_t;

    // Called when the owning graph starts playing
    public override void OnGraphStart(Playable playable)
    {

    }

    // Called when the owning graph stops playing
    public override void OnGraphStop(Playable playable)
    {

    }

    // Called when the state of the playable is set to Play
    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        Debug.Log("Behaviour play");
        gameManager = GameObject.FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            NoteData noteData = gameManager.notes.Find(n => n.noteType == noteType);

            if (noteData != null)
            {
                notePrefab = noteData.notePrefab;
                lanePrefab = noteData.lanePrefab;
                note = GameObject.Instantiate(notePrefab);
                lane = GameObject.Instantiate(lanePrefab);
                Lane laneComponent = lane.GetComponent<Lane>();
                note.transform.LookAt(laneComponent.judge.transform);
                startPos = laneComponent.start.transform;
                endPos = laneComponent.end.transform;
            }
        }
    }

    // Called when the state of the playable is set to Paused
    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        Debug.Log("Behaviour pause");
#if UNITY_EDITOR
        if (note != null)
        {

            GameObject.DestroyImmediate(note);
            note = null;
        }
        if (lane != null)
        {
            GameObject.DestroyImmediate(lane);
            lane = null;
        }
#endif
        if (note != null)
        {
            GameObject.Destroy(note);
            note = null;
        }
        if (lane != null)
        {
            GameObject.Destroy(lane);
            lane = null;
        }

    }

    // Called each frame while the state is set to Play
    public override void PrepareFrame(Playable playable, FrameData info)
    {
        if (note == null || startPos == null || endPos == null) return;
        float t = (float)playable.GetTime() / (float)playable.GetDuration();
        d_t = t - d_t;
        Debug.Log($"getTime: {playable.GetTime()} getDuration: {playable.GetDuration()} d_t: {d_t}");
        note.transform.position = Vector3.Lerp(startPos.position, endPos.position, t);
    }
}
