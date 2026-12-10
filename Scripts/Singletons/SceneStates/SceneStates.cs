using Godot;
using System.Collections.Generic;

namespace MyFathersHomeProject.Scripts.Singletons.SceneStates;
public partial class SceneStates : Node
{
    public static SceneStates Instance { get; private set; }
    
    public StateData Data = new();

    public override void _Ready() => Instance = this;
    
    public void MarkInteracted(NodePath path) => Data.InteractedItems.Add(path);
    public bool HasInteracted(NodePath path) => Data.InteractedItems.Contains(path);
    public void ClearInteracted() => Data.InteractedItems.Clear();
    public void ResetStateData() => Data = new StateData();
}

public class StateData
{
    /// <summary>
    /// Holds what items have been interacted with between scenes. This is so double interactions do not occur.
    /// </summary>
    public readonly HashSet<NodePath> InteractedItems = new();
    public Dictionary<string, State> SetStates = new(); // unused for now
    
    // dad knocks scene
    public bool BedroomDoorOpened;
    public bool ClothesPickedUp;
    public bool ClothesPutAway;
    public bool ClothesBeingHeld => ClothesPickedUp && !ClothesPutAway;
}

public class State
{
    // unused for now
}

