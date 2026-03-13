using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPDodgeView : AView
{
    [SerializeField] PlayerPic reactivePlayer;
    [SerializeField] Transform continerPlayer;
    [SerializeField] GameObject playerPicPrefab;

    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);

        reactivePlayer.Initialize(characterManager.GetPartyLeader(gameManager.activePlayerIndex).sprite);

        Character[] playerCharacters = characterManager.GetParty(gameManager.activePlayerIndex);

        for (int i = 0; i < playerCharacters.Length; i++)
        {
            int a = i;
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, continerPlayer).GetComponent<PlayerPic>();
            pic.Initialize(characterManager.GetParty(gameManager.activePlayerIndex)[i].sprite, delegate
            {
                UIManager.Show(UIManager.GetView<TPActionView>(), false, true);
            });
        }
    }
}
