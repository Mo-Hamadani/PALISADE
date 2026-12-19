using UnityEngine;

public enum Speaker
{
    Player,
    OtherGuy //name of other speaker
}

[System.Serializable]
public class DialogueLine
{
    public Speaker speaker;
    [TextArea(2, 4)] public string text;
}