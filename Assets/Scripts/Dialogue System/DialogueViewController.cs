using UnityEngine;
using UnityEngine.UI;

public class DialogueViewController : MonoBehaviour
{
    public Image leftPortrait;
    public Image rightPortrait;

    public Image cgImage;

    public void ShowSpeaker(DialogueSpeaker speaker)
    {
        if (speaker == null) 
        {
            return;
        }

        if (speaker.side == SpeakerSide.Left)
        {
            leftPortrait.sprite = speaker.portrait;
            leftPortrait.gameObject.SetActive(true);
        }
        else
        {
            rightPortrait.sprite = speaker.portrait;
            rightPortrait.gameObject.SetActive(true);
        }
    }

    public void ClearSpeaker(DialogueSpeaker speaker)
    {
        if (speaker == null) 
        {
            return;
        }

        if (speaker.side == SpeakerSide.Left)
        {
            leftPortrait.gameObject.SetActive(false);
        }
        else
        {
            rightPortrait.gameObject.SetActive(false);
        }
    }

    public void ShowCG(Sprite sprite)
    {
        if (sprite == null) 
        {
            return;
        }

        cgImage.sprite = sprite;
        cgImage.gameObject.SetActive(true);
    }

    public void HideCG()
    {
        cgImage.gameObject.SetActive(false);
    }
}