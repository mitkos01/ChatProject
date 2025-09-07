using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VoiceMessageUI : MessageUI
{
    public Button playButton;
    public TMP_Text voiceText;
    
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public override void Setup(Message msg, ChatManager manager, bool showCommentButton = true)
    {
        messageData = msg;
        chatManager = manager;

        authorText.text = msg.Author;
        dateText.text = msg.DateString;
        voiceText.text = "Voice message";

        if (audioSource != null && msg.voiceClip != null)
        {
            audioSource.clip = msg.voiceClip;
        }

        playButton.onClick.RemoveAllListeners();
        playButton.onClick.AddListener(PlayVoice);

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

    public void PlayVoice()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
        }
    }
}