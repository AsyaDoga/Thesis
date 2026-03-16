using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TPAttackView : AView
{
    [SerializeField] PlayerPic playerPic;
    [SerializeField] Transform continerPlayer;
    [SerializeField] GameObject playerPicPrefab;

    [SerializeField] Button meleeBtn;
    [SerializeField] Button rangedAttackBtn;
    [SerializeField] Button yesBtn;
    [SerializeField] Button noBtn;

    [SerializeField] GameObject[] views;

    bool isReaction;

    public override void Initialize()
    {
        for (int i = 0; i < views.Length; i++) { views[i].SetActive(i == 0); }

        meleeBtn.onClick.RemoveAllListeners();
        meleeBtn.onClick.AddListener(() => Show(2));

        rangedAttackBtn.onClick.RemoveAllListeners();
        rangedAttackBtn.onClick.AddListener(() => Show(3));

        yesBtn.onClick.RemoveAllListeners();
        yesBtn.onClick.AddListener(() => Show(3));

        noBtn.onClick.RemoveAllListeners();
        noBtn.onClick.AddListener(() => Show(1));
    }

    public override void DoShow(object args)
    {
        base.DoShow(args);

        Show(0);
        UIManager.ActivateNextButton(false);

        isReaction = UIManager.GetPrevView() == UIManager.GetView<TPReactionView>();
        int reactivePlayerIndex = gameManager.activePlayerIndex == 0 ? 1 : 0;

        playerPic.Initialize(characterManager.GetPartyLeader(isReaction ? gameManager.activePlayerIndex : reactivePlayerIndex).sprite);

        Character[] playerCharacters = characterManager.GetParty(gameManager.activePlayerIndex);

        for (int i = 0; i < playerCharacters.Length; i++)
        {
            int a = i;
            PlayerPic pic = Utility.Instance.CreateObject(playerPicPrefab, continerPlayer).GetComponent<PlayerPic>();
            pic.Initialize(characterManager.GetParty(isReaction ? gameManager.activePlayerIndex : reactivePlayerIndex)[i].sprite, delegate
            {
                Show(1);
            });
        }
    }

    void Show(int viewNo)
    {
        for (int i = 0; i < views.Length; i++) { views[i].SetActive(i == viewNo); }

        CheckIfLastView(viewNo);
    }

    void CheckIfLastView(int viewNo)
    {
        if (viewNo == views.Length - 1)
        {
            UIManager.OverrideNextButton(() => UIManager.Show(isReaction ? UIManager.GetView<TPActionView>() : UIManager.GetView<TPResolutionView>(), false, true));
            UIManager.ActivateNextButton(true);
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
