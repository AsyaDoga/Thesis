using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPActivationView : AView
{
    [SerializeField] PlayerPic activePlayer;
    [SerializeField] Transform continerPlayer;
    [SerializeField] GameObject playerPicPrefab;

    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        activePlayer.Initialize(characterManager.GetPartyLeader(gameManager.activePlayerIndex).sprite);

        int reactivePlayerIndex = gameManager.activePlayerIndex == 0 ? 1 : 0;
        Character[] playerCharacters = characterManager.GetParty(reactivePlayerIndex);

        for (int i = 0; i < playerCharacters.Length; i++)
        {
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, continerPlayer).GetComponent<PlayerPic>();
            pic.Initialize(characterManager.GetParty(reactivePlayerIndex)[i].sprite);
        }
    }
}
