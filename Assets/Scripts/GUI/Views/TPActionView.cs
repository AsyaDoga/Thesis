
using UnityEngine;
using UnityEngine.UI;

public class TPActionView : ViewWithPic
{
    [SerializeField] Button assistButton;
    [SerializeField] Button attackButton;
    [SerializeField] Button dodgeButton;

    public override void Initialize()
    {
        assistButton.enabled = true;
        assistButton.onClick.RemoveAllListeners();
        assistButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAssistView>(), false, true));

        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAttackView1>(), false, true));

        dodgeButton.onClick.RemoveAllListeners();
        dodgeButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPDodgeView>(), false, true));
    }

    public override void DoShow(object args)
    {
        gameManager.isReacting = false;

        base.DoShow(args);

        assistButton.enabled = gameManager.players[GetActivePlayerIndex()].HasModelOtherThanCurrent();

        gameManager.players[GetReactivePlayerIndex()].ResetActivations();
    }

    protected override Player GetCurrentPlayer()
    {
        return gameManager.players[GetActivePlayerIndex()];
    }
}
