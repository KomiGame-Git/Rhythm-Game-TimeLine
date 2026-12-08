using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

[System.Serializable]
public class NotePlayableAsset : PlayableAsset
{
    [SerializeField]
    private NoteType noteType;

    // Factory method that generates a playable based on this asset
    public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
    {
        var playable = ScriptPlayable<NotePlayableBehaviour>.Create(graph);
        NotePlayableBehaviour behaviour = playable.GetBehaviour();
        behaviour.noteType = noteType;
        return playable;
    }
}
