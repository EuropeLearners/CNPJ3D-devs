using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

public class AudioData
{
    public string resText;
    public byte[] audData;
    public bool isFirst;
}

public class ConvaiGRPCWebAPI : MonoBehaviour
{

    [DllImport("__Internal")]
    private static extern void SendingChatData(string who, string what);

    [DllImport("__Internal")]
    private static extern void startAudioChunk();


    [DllImport("__Internal")]
    private static extern void sendTextChunk(string text);

    [DllImport("__Internal")]
    private static extern void endAudioChunk();

    [DllImport("__Internal")]
    private static extern void initializeConvaiClient(string apiKey, string characterId, bool enableAudioRecorder, bool enableAudioPlayer);

    public static ConvaiGRPCWebAPI Instance;

    public GameObject activeCharacter;

    [HideInInspector] public ConvaiNPC activeConvaiNPC;

    [HideInInspector] public string APIKey;

    [SerializeField] private GameObject recordingMarker;

    [SerializeField] private TextMeshProUGUI UserText;


    public ConvaiNPC convaiNPC;

    public void sendTextData(string textToAsk)
    {
        sendTextChunk(textToAsk);
        convaiNPC.NPC_Status(true);

    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ConvaiAPIKeySetup APIKeyScriptableObject = Resources.Load<ConvaiAPIKeySetup>("ConvaiAPIKey");

        if (APIKeyScriptableObject != null)
        {
            APIKey = APIKeyScriptableObject.APIKey;
        }
        else
        {
            Debug.LogError("No API Key data found. Please complete the Convai Setup. In the Menu Bar, click Convai > Setup.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Character" && other.gameObject.GetComponent<ConvaiNPC>() != null)
        {
            if (activeCharacter != null)
            {
                activeConvaiNPC = activeCharacter.GetComponent<ConvaiNPC>();
                activeConvaiNPC.isCharacterActive = false;
            }

            activeCharacter = other.gameObject;
            activeConvaiNPC = activeCharacter.GetComponent<ConvaiNPC>();

            activeConvaiNPC.isCharacterActive = true;

            initializeConvaiClient(APIKey, activeConvaiNPC.CharacterID, true, false);
        }
    }

    private float[] Convert16BitByteArrayToFloatAudioClipData(byte[] source)
    {
        var convertedSize = source.Length / sizeof(short);
        var data = new float[convertedSize];

        var byteIdx = 0;
        var dataIdx = 0;

        while (byteIdx < source.Length)
        {
            var sample = BitConverter.ToInt16(source, byteIdx);
            var normalizedSample = sample / 32768.0f;

            data[dataIdx] = normalizedSample;

            byteIdx += sizeof(short);
            dataIdx++;
        }

        return data;
    }

    public AudioClip ProcessByteAudioDataToAudioClip(byte[] byteAudio, string stringSampleRate)
    {
        // trim 44 bytes of header
        /*
        var trimmedByteAudio = new byte[byteAudio.Length - 44];

        for (int i = 0, j = 44; i < byteAudio.Length - 44; i++, j++) trimmedByteAudio[i] = byteAudio[j];
        */
        var samples = Convert16BitByteArrayToFloatAudioClipData(byteAudio);

        var channels = 1;
        var sampleRate = int.Parse(stringSampleRate);

        if (samples.Length > 0)
        {
            var clip = AudioClip.Create("ClipName", samples.Length, channels, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
        else
            return null;
    }

    public AudioClip ProcessByteAudioDataToTrimmedAudioClip(byte[] byteAudio, string stringSampleRate)
    {
        // trim 44 bytes of header

        var trimmedByteAudio = new byte[byteAudio.Length - 44];

        for (int i = 0, j = 44; i < byteAudio.Length - 44; i++, j++) trimmedByteAudio[i] = byteAudio[j];

        var samples = Convert16BitByteArrayToFloatAudioClipData(trimmedByteAudio);

        var channels = 1;
        var sampleRate = int.Parse(stringSampleRate);

        if (samples.Length > 0)
        {
            var clip = AudioClip.Create("ClipName", samples.Length, channels, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
        else
            return null;
    }

    public void StartRecordAudio()
    {
        recordingMarker.SetActive(true);
        startAudioChunk();
    }

    public void StopRecordAudio()
    {
        endAudioChunk();
        recordingMarker.SetActive(false);
    }

    string tempText;

    public void OnUserResponseRecieved(string text)
    {
        UserText.text = text;

        if (!Application.isEditor && text != "" && tempText != text)
        {
            tempText = text;
            SendingChatData("user", text);
        }
    }

    public void OnAudioResponseRecieved(string audData)
    {
        AudioData audioData = JsonConvert.DeserializeObject<AudioData>(audData);

        activeConvaiNPC.audioDataList.Add(audioData);
    }
}
