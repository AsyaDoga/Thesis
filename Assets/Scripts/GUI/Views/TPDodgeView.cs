using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPDodgeView : AView
{
    [SerializeField] PlayerPic playerPic;
    [SerializeField] Transform continerPlayer;
    [SerializeField] GameObject playerPicPrefab;

    public override void Initialize()
    {
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);

        bool isReaction = UIManager.GetPrevView() == UIManager.GetView<TPReactionView>();
        int reactivePlayerIndex = gameManager.activePlayerIndex == 0 ? 1 : 0;

        playerPic.Initialize(characterManager.GetPartyLeader(isReaction ? gameManager.activePlayerIndex : reactivePlayerIndex).sprite);

        Character[] playerCharacters = characterManager.GetParty(isReaction ? gameManager.activePlayerIndex : reactivePlayerIndex);

        for (int i = 0; i < playerCharacters.Length; i++)
        {
            int a = i;
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, continerPlayer).GetComponent<PlayerPic>();
            pic.Initialize(characterManager.GetParty(isReaction ? gameManager.activePlayerIndex : reactivePlayerIndex)[i].sprite, delegate
            {
                if (isReaction)
                    UIManager.Show(UIManager.GetView<TPActionView>(), false, true);
                else
                    UIManager.Show(UIManager.GetView<TPResolutionView>(), false, true);
            });
        }
    }
    public override void DoHide()
    {
        base.DoHide();

        foreach (Transform child in continerPlayer)
        {
            Destroy(child.gameObject);
        }
    }
}
