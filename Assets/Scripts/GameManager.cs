using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    GameObject cameraObj;

    public List<NoteData> notes = new List<NoteData>();

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position = cameraObj.transform.position;
    }

}

[System.Serializable]
public class NoteData
{
    public NoteType noteType;
    public GameObject notePrefab;

    public GameObject lanePrefab;
}


public enum NoteType
{
    Lane_F_NORMAL,
    Lane_G_NORMAL,
    Lane_H_NORMAL,
    Lane_J_NORMAL,
}