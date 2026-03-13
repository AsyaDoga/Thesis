using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartySelectionView : AView
{
    [SerializeField] Transform continerPlayer1;
    [SerializeField] Transform continerPlayer2;
    [SerializeField] GameObject playerPicPrefab;

    public override void Initialize()
    {
        Character[] player1Characters = characterManager.GetParty(0);
        Character[] player2Characters = characterManager.GetParty(1);

        for (int i = 0; i < player1Characters.Length; i++)
        {
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, continerPlayer1).GetComponent<PlayerPic>();
            pic.Initialize(characterManager.GetParty(0)[i].sprite);
        }
        for (int i = 0; i < player2Characters.Length; i++)
        {
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, continerPlayer2).GetComponent<PlayerPic>();
            pic.Initialize(characterManager.GetParty(1)[i].sprite);
        }
    }
}
