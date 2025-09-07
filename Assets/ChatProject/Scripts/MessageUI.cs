using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MessageUI : MonoBehaviour
{
    [Header("Message Info")]
    public TMP_Text authorText;
    public TMP_Text contentText;
    public TMP_Text dateText;
    
    [Header("Comment Elements")]
    public Button commentButton;
    public TMP_Text commentCountText;
    
    protected Message messageData;
    protected ChatManager chatManager;

    public virtual void Setup(Message msg, ChatManager manager, bool showCommentButton = true)
    {
        messageData = msg;
        chatManager = manager;

        authorText.text = msg.Author;
        dateText.text = msg.DateString;
        contentText.text = msg.Text;

        if (showCommentButton)
        {
            UpdateCommentCounter();
            commentButton.gameObject.SetActive(true);
            
            commentButton.onClick.RemoveAllListeners();
            commentButton.onClick.AddListener(() =>
            {
                chatManager.OpenCommentPanel(messageData);
            });
        }
        else
        {
            commentButton.gameObject.SetActive(false);
            commentCountText.gameObject.SetActive(false);
        }
    }

    public void UpdateCommentCounter()
    {
        int commentCount = messageData.Comments.Count;
        
        if (commentCount > 0)
        {
            commentCountText.gameObject.SetActive(true);
            commentCountText.text = commentCount.ToString();
        }
        else
        {
            commentCountText.gameObject.SetActive(false);
        }
    }

    public Message GetMessageData()
    {
        return messageData;
    }
}