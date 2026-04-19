
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionElement : MonoBehaviour
{
    [SerializeField] Button yesBtn;
    [SerializeField] Button noBtn;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] PlayerPic playerPic;

    public void Initialize(string question, System.Action yesAction, System.Action noAction)
    {
        text.text = question;

        yesBtn.onClick.RemoveAllListeners();
        yesBtn.onClick.AddListener(() => yesAction());

        noBtn.onClick.RemoveAllListeners();
        noBtn.onClick.AddListener(() => noAction());
    }
    public void Initialize(string question, Sprite sprite, System.Action yesAction, System.Action noAction)
    {
        Initialize(question, yesAction, noAction);
        playerPic.Initialize(sprite);
    }
}
