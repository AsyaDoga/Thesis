using System.Collections;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    [SerializeField] Character[] tutorialStartCharacters1;
    [SerializeField] Character[] tutorialStartCharacters2;

    GameManager gameManager;

    public void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    public Character GetPartyLeader(int playerIndex)
    {
        if(gameManager.isTutorial)
        {
            switch (playerIndex)
            {
                case 0:
                    return tutorialStartCharacters1[0];
                case 1:
                    return tutorialStartCharacters2[0];
            }
        }
        
        return null;
    }

    public Character[] GetParty(int playerIndex)
    {
        switch (playerIndex)
        {
            case 0:
                return tutorialStartCharacters1;
            case 1:
                return tutorialStartCharacters2;
        }
        return null;
    }
}