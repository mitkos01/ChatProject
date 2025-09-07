using System;
using System.Collections.Generic;
using UnityEngine;

public enum MessageType
{
    Text,
    Voice
}

public class Message
{
    public string Author;
    public string Text;
    public MessageType messageType;
    public AudioClip voiceClip;
    public float voiceDuration;

    public string DateString;

    [NonSerialized] public List<Message> Comments = new List<Message>();

    public Message()
    {
        messageType = MessageType.Text;
        DateString = DateTime.Now.ToString("HH:mm dd/MM");
    }

    public Message(string author, string text)
    {
        Author = author;
        Text = text;
        messageType = MessageType.Text;
        DateString = DateTime.Now.ToString("HH:mm dd/MM");
    }

    public Message(string author, AudioClip clip, float duration)
    {
        Author = author;
        voiceClip = clip;
        voiceDuration = duration;
        messageType = MessageType.Voice;
        DateString = DateTime.Now.ToString("HH:mm dd/MM");
    }
}