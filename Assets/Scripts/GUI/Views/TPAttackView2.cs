using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

public class TPAttackView2 : ViewWithPic
{
    [SerializeField] GameObject buttonPrefab;
    [SerializeField] Transform buttonContainer;

    public override void Initialize()
    {
    }
    public override void DoShow(object args)
    {
        base.DoShow(args);

        UIManager.ActivateNextButton(false);
        UIManager.ActivateBackButton(false);

        Weapon[] weapons = GetCurrentPlayer().GetActiveModel().character.weapons;
        foreach (Weapon weapon in weapons)
        {
            EditableButton ebtn = Utility.Instance.CreateObject(buttonPrefab, buttonContainer).GetComponent<EditableButton>();
            ebtn.SetText(weapon.name);
            if (weapon.type == Weapon.WeaponType.Melee)
                ebtn.SetAction(delegate
                {
                    UIManager.Show(UIManager.GetView<TPAttackView3>());
                    GetCurrentPlayer().GetActiveModel().SetWeapon(weapon);
                });
            else if (weapon.type == Weapon.WeaponType.Ranged)
                ebtn.SetAction(delegate
                {
                    UIManager.Show(UIManager.GetView<TPAttackView4>());
                    GetCurrentPlayer().GetActiveModel().SetWeapon(weapon);
                });
        }
    }

    public override void DoHide()
    {
        base.DoHide();

        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }
    }

    protected override Player GetCurrentPlayer()
    {
        int index = gameManager.isReacting ? GetReactivePlayerIndex() : GetActivePlayerIndex();
        return gameManager.players[index];
    }
}
