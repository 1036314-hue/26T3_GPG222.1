using UnityEngine;

public class PlayerName : MonoBehaviour
{

    public void NamePlayer(string name)
    {
        JoiningManager.instance.playerName = name;
    }
}
