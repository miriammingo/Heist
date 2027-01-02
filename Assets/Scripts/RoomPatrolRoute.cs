using System;
using UnityEngine;

/// <summary>
/// Links a museum room with the patrol route a guard should follow to watch it.
/// It is filled in from the Inspector, so no object names are written in the code.
/// </summary>
[Serializable]
public class RoomPatrolRoute
{
    [Tooltip("Same id as in the room's MuseumRoomZone (for example Gallery_A).")]
    [SerializeField] private string roomId;

    [Tooltip("Points the guard walks through to watch this room, in order.")]
    [SerializeField] private Transform[] patrolPoints;

    public string RoomId => roomId;
    public Transform[] PatrolPoints => patrolPoints;
}