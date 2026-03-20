
using UnityEngine;
using UnityEngine.UI;

public class TPActionView : ViewWithPic
{
    [SerializeField] Button assistButton;
    [SerializeField] Button attackButton;
    [SerializeField] Button dodgeButton;

    public override void Initialize()
    {
        assistButton.onClick.RemoveAllListeners();
        assistButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAssistView>(), false, true));

        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPAttackView4>(), false, true));

        dodgeButton.onClick.RemoveAllListeners();
        dodgeButton.onClick.AddListener(() => UIManager.Show(UIManager.GetView<TPDodgeView>(), false, true));
    }

    protected override Character GetCurrentPlayer()
    {
        return gameManager.players[gameManager.activePlayerIndex].GetActiveModel();
    }
}
