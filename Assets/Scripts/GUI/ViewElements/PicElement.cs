using UnityEngine;
using UnityEngine.UI;

public class PicElement : MonoBehaviour
{
    [SerializeField] Image image;

    public void Initialize(Sprite sprite)
    {
        image.sprite = sprite;
    }
}
