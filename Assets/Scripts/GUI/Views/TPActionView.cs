
using UnityEngine;
using UnityEngine.UI;

public class TPActionView : ViewWithPic
{
    [SerializeField] Button noneButton;
    [SerializeField] Button assistButton;
    [SerializeField] Button attackButton;
    [SerializeField] Button dodgeButton;
    [SerializeField] Button deathblowButton;

    public override void Initialize()
    {
        noneButton.onClick.RemoveAllListeners();
        noneButton.onClick.AddListener(CheckForNextScreen);

        assistButton.onClick.RemoveAllListeners();
        assistButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAssistView>()));

        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAttackView1>()));

        dodgeButton.onClick.RemoveAllListeners();
        dodgeButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPDodgeView>()));

        deathblowButton.onClick.RemoveAllListeners();
        deathblowButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPDeathblowView>()));
    }

    public override void DoShow(object args)
    {
        gameManager.isReacting = false;

        base.DoShow(args);

        assistButton.enabled = false; // gameManager.players[GetActivePlayerIndex()].HasModelOtherThanCurrent();

        gameManager.players[GetReactivePlayerIndex()].ResetActivations();
    }

    protected override Player GetCurrentPlayer()
    {
        return gameManager.players[GetActivePlayerIndex()];
    }
}
