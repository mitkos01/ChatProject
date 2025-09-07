using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ChatManager : MonoBehaviour
{
    [Header("MainChatPanel")]
    public Transform messageContainer;
    public GameObject textMessagePrefab;
    public GameObject voiceMessagePrefab;
    public TMP_InputField mainInput;
    public Button sendButton;
    public Button voiceButton;
    public ScrollRect mainScroll;

    [Header("CommentsPanel")]
    public GameObject commentPanel;
    public Transform commentContainer;
    public Button backButton;
    public ScrollRect commentScroll;

    private List<Message> messages = new List<Message>();
    private Message currentCommentTarget = null;
    private MessageUI currentCommentTargetUI = null;
    
    private bool isRecording = false;
    private AudioClip recordedClip;
    private float recordingStartTime;

    private void Start()
    {
        sendButton.onClick.AddListener(SendTextMessage);
        voiceButton.onClick.AddListener(ToggleVoiceRecording);
        backButton.onClick.AddListener(CloseCommentPanel);

        commentPanel.SetActive(false);
    }


    public void OpenCommentPanel(Message msg)
    {
        currentCommentTarget = msg;
        currentCommentTargetUI = FindMessageUI(msg);
        
        commentPanel.SetActive(true);

        foreach (Transform child in commentContainer)
            Destroy(child.gameObject);

        foreach (var comment in msg.Comments)
            CreateCommentUI(comment);


        mainInput.placeholder.GetComponent<TMP_Text>().text = "Comment on " + msg.Author;
        ScrollToBottom(commentScroll);
    }

    public void CloseCommentPanel()
    {
        commentPanel.SetActive(false);
        currentCommentTarget = null;
        currentCommentTargetUI = null;
        mainInput.placeholder.GetComponent<TMP_Text>().text = "Write a message...";
    }

    public void SendTextMessage()
    {
        if (string.IsNullOrEmpty(mainInput.text)) return;

        Message newMsg = new Message("User", mainInput.text);

        if (currentCommentTarget == null)
        {
            messages.Add(newMsg);
            CreateMessageUI(newMsg, messageContainer);
            ScrollToBottom(mainScroll);
        }
        else
        {
            currentCommentTarget.Comments.Add(newMsg);
            CreateCommentUI(newMsg);
            
            if (currentCommentTargetUI != null)
            {
                currentCommentTargetUI.UpdateCommentCounter();
            }
            
            ScrollToBottom(commentScroll);
        }

        mainInput.text = "";
    }

    public void ToggleVoiceRecording()
    {
        if (!isRecording)
        {
            StartRecording();
        }
        else
        {
            StopRecording();
        }
    }

    private void StartRecording()
    {
        if (Microphone.devices.Length > 0)
        {
            isRecording = true;
            recordingStartTime = Time.time;
            recordedClip = Microphone.Start(null, false, 10, 44100);
            
            voiceButton.GetComponentInChildren<TMP_Text>().text = "Stop";
            voiceButton.GetComponent<Image>().color = Color.red;
            
            sendButton.interactable = false;
            mainInput.interactable = false;
        }
    }

    private void StopRecording()
    {
        if (isRecording)
        {
            Microphone.End(null);
            isRecording = false;
            float duration = Time.time - recordingStartTime;
            
            Message voiceMsg = new Message("User", recordedClip, duration);
            
            if (currentCommentTarget == null)
            {
                messages.Add(voiceMsg);
                CreateMessageUI(voiceMsg, messageContainer);
                ScrollToBottom(mainScroll);
            }
            else
            {
                currentCommentTarget.Comments.Add(voiceMsg);
                CreateCommentUI(voiceMsg);
                
                if (currentCommentTargetUI != null)
                {
                    currentCommentTargetUI.UpdateCommentCounter();
                }
                
                ScrollToBottom(commentScroll);
            }
            
            voiceButton.GetComponentInChildren<TMP_Text>().text = "Voice";
            voiceButton.GetComponent<Image>().color = Color.white;
            
            sendButton.interactable = true;
            mainInput.interactable = true;
        }
    }


    private void CreateMessageUI(Message msg, Transform parent)
    {
        GameObject prefabToUse = (msg.messageType == MessageType.Text) ? textMessagePrefab : voiceMessagePrefab;
        GameObject newMsg = Instantiate(prefabToUse, parent);
        
        MessageUI ui = newMsg.GetComponent<MessageUI>();
        
        if (ui is VoiceMessageUI)
        {
            StartCoroutine(DelayedSetup(ui, msg));
        }
        else
        {
            ui.Setup(msg, this, true);
        }
    }

    private void CreateCommentUI(Message msg)
    {
        GameObject prefabToUse = (msg.messageType == MessageType.Text) ? textMessagePrefab : voiceMessagePrefab;
        GameObject newComment = Instantiate(prefabToUse, commentContainer);
        
        MessageUI ui = newComment.GetComponent<MessageUI>();
        
        if (ui is VoiceMessageUI)
        {
            StartCoroutine(DelayedSetup(ui, msg));
        }
        else
        {
            ui.Setup(msg, this, true);
        }
    }

    private MessageUI FindMessageUI(Message targetMsg)
    {
        foreach (Transform child in messageContainer)
        {
            MessageUI ui = child.GetComponent<MessageUI>();
            if (ui != null && ui.GetMessageData() == targetMsg)
            {
                return ui;
            }
        }
        return null;
    }

    private void ScrollToBottom(ScrollRect scroll)
    {
        Canvas.ForceUpdateCanvases(); 
        scroll.verticalNormalizedPosition = 0;
        Canvas.ForceUpdateCanvases();
    }

    private System.Collections.IEnumerator DelayedSetup(MessageUI ui, Message msg)
    {
        yield return null;
        ui.Setup(msg, this, true);
    }

}