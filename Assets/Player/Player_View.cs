using TMPro;
using UnityEngine;
using Unity.Netcode;
using System.Collections;
using System.Runtime.CompilerServices;

public class Player_View : NetworkBehaviour
{
    private GameObject scoreObject1;
    private GameObject scoreObject2;

    [SerializeField]
    private TextMeshProUGUI scoreText1;
    [SerializeField]
    private TextMeshProUGUI scoreText2;

    [SerializeField]   
    private Player_Model player_Model;

    private string playerName;

    //Calls when the object joins the network
    public override void OnNetworkSpawn()
    {
        
        //These are attached to the player so should never be unable to connect onspawn
        player_Model = GetComponent<Player_Model>();
        player_Model.ScoreChange += ScoreUp;
        StartCoroutine(GrabUI());
    }

   
    //Recieve info from Model Script to update the UI locally on clients 
    public void ScoreUp(ulong playerId, int score)
    {

        Debug.Log("Player ID = " + playerId);
        
        //Checking playerID Ulong to see which part of the UI to update
        if (playerId == 0)
        {
            Debug.Log("Player 1 score");
            scoreText1.text = "Player 1 Score: " + score.ToString();
        }
        if (playerId == 1)
        {
            Debug.Log("Player 2 score");
            scoreText2.text = "Player 2 Score: " + score.ToString();
        }
    }

    private IEnumerator GrabUI()
    {
        while (scoreObject1 == null || scoreObject2 == null)
        {
            //Find the scoring UI
            scoreObject1 = GameObject.FindGameObjectWithTag("Score1");
            scoreObject2 = GameObject.FindGameObjectWithTag("Score2");

            yield return null;
        }
        
        scoreText1 = scoreObject1.GetComponent<TextMeshProUGUI>();
        scoreText2 = scoreObject2.GetComponent<TextMeshProUGUI>();
        
        
    }
}
