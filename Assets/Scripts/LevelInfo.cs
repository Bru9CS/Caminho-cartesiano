using System;
using UnityEngine;

[Serializable]
public struct Level
{
    public string name;
    public string description;
    public string sceneName;
}

[CreateAssetMenu(fileName = "LevelInfo", menuName = "Scriptable Objects/LevelInfo")]
public class LevelInfo : ScriptableObject
{
    public int currentLevel;
    public Level[] levels;
}