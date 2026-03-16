
using UnityEngine;
using UnityEngine.UI;

public class TPActionView : AView
{
    [SerializeField] PlayerPic activePlayer;


    [SerializeField] Button assistButton;
    [SerializeField] Button attackButton;
    [SerializeField] Button dodgeButton;

    public override void Initialize()
    {
        assistButton.onClick.RemoveAllListeners();
        assistButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAssistView>(), false, true));

        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAttackView>(), false, true));

        dodgeButton.onClick.RemoveAllListeners();
        dodgeButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPDodgeView>(), false, true));
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);

        activePlayer.Initialize(characterManager.GetPartyLeader(gameManager.activePlayerActiveModelIndex).sprite);
    }
}
