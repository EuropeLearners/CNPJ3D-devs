// Jai Shree Ram



using System;
using System.Collections;

using UnityEngine;

using UnityEngine.SceneManagement;

using TMPro;

using System.Collections.Generic;
using System.Runtime.InteropServices;



// This script uses gRPC for streaming and is a work in progress
// Edit this script directly to customize your intelligent NPC character

public class ConvaiNPC : MonoBehaviour
{
    // do not edit
    public string sessionID = "-1";

    [HideInInspector]
    public string stringCharacterText = "";

    List<ResponseAudio> ResponseAudios = new List<ResponseAudio>();

    [DllImport("__Internal")]
    private static extern void SendingChatData(string who, string what);

    [DllImport("__Internal")]
    private static extern void SendingNPCStatus(string isTrue);
    public class ResponseAudio
    {
        public AudioClip audioClip;
        public string audioTranscript;
    };

    [SerializeField] public string CharacterID;

    private AudioSource audioSource;
    private Animator characterAnimator;

    [SerializeField] private TextMeshProUGUI CharacterText;

    bool animationPlaying = false;

    bool playingStopLoop = false;

    private int recordingLength = 30;

    private ConvaiGRPCWebAPI grpcAPI;

    [SerializeField] public bool isCharacterActive;
    [SerializeField] bool enableTestMode;
    [SerializeField] string testUserQuery;

    [HideInInspector]
    public List<AudioData> audioDataList = new List<AudioData>();

    private string APIKey;

    public static bool isMobile;
 //   bool coolDownTime;

    private void Awake()
    {
        grpcAPI = FindObjectOfType<ConvaiGRPCWebAPI>();
        audioSource = GetComponent<AudioSource>();
        characterAnimator = GetComponent<Animator>();
    }


    public CrazyMinnow.SALSA.Salsa salsaInstance; // reference to Salsa
    public CrazyMinnow.SALSA.Emoter emoterInstance; // reference to Emoter

    public CrazyMinnow.SALSA.Eyes eyesInstance;


    private void Start()
    {



        if (Application.isMobilePlatform)
        {
            togglingIsMobile();
        }

#if UNITY_WEBGL == true && UNITY_EDITOR == false
        WebGLInput.captureAllKeyboardInput = false;
#endif


        ConvaiAPIKeySetup APIKeyScriptableObject = Resources.Load<ConvaiAPIKeySetup>("ConvaiAPIKey");

        if (APIKeyScriptableObject != null)
        {
            APIKey = APIKeyScriptableObject.APIKey;
        }
        else
        {
            Debug.LogError("No API Key data found. Please complete the Convai Setup. In the Menu Bar, click Convai > Setup.");
        }

        StartCoroutine(playAudioInOrder());





        salsaInstance.configReady = true; // ensure the gatekeeper is bypassed.
        salsaInstance.Initialize(); // this performs the helper data baking.

        emoterInstance.configReady = true; // ensure the gatekeeper is bypassed.
        emoterInstance.Initialize(); // this performs the helper data baking.


        eyesInstance.Initialize(); // configure calculation gizmos

        // Bake configuration data into controllers.
        eyesInstance.UpdateRuntimeExpressionControllers(ref eyesInstance.heads);
        eyesInstance.UpdateRuntimeExpressionControllers(ref eyesInstance.eyes);
        eyesInstance.UpdateRuntimeExpressionControllers(ref eyesInstance.blinklids);
        eyesInstance.UpdateRuntimeExpressionControllers(ref eyesInstance.tracklids);

        
    }



    public void toggleCoolDown()
    {
       // coolDownTime = true;
    }


    public void togglingIsMobile()
    {
        isMobile = true;
    }




    public void welcomeWithName(string name)
    {
        NPC_Status(true);
    //    Invoke("toggleCoolDown", 5);

        if (isMobile)
        {
            grpcAPI.sendTextData("welcome customer name : " + name + " then instruct customer to \"Hold and touch on screen to ask any question  \"");

        }
        else
        {
            grpcAPI.sendTextData("welcome customer name : " + name + " then instruct customer to \"Hold spacebar to ask any question \"");

        }
    }

    string tempText;



    public void keyPressed(string value)
    {
     //   if (coolDownTime)
        {

            if (value == "true")
            {
                grpcAPI.StartRecordAudio();
            }
            if (value == "false")
            {
                grpcAPI.StopRecordAudio();

                NPC_Status(true);
            }
        }
    }


    //For checking when NPC speaking

    bool tempSpeaking;
    public void NPC_Status(bool currentStatus)
    {



        if (currentStatus)
        {
            Debug.Log("NPC_Busy");
            SendingNPCStatus("NPC_Busy");
        }
        else
        {
            Debug.Log("NPC_free");
            SendingNPCStatus("NPC_free");
        }



    }



    IEnumerator invokeDelayNPC()
    {

        yield return new WaitForSeconds(2);

        if (!audioSource.isPlaying)
        {
            NPC_Status(false);
        }
    }


    private void Update()
    {


        if (audioSource.isPlaying && !tempSpeaking)
        {
            NPC_Status(true);
        }

        if (!audioSource.isPlaying && tempSpeaking)
        {
            //  NPC_Status(false);

            StartCoroutine(invokeDelayNPC());

        }

        tempSpeaking = audioSource.isPlaying;




        if (isMobile)
        {
           // if (coolDownTime)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    //  grpcAPI.StartRecordAudio();
                }
                if (Input.GetMouseButtonUp(0))
                {
                    //  grpcAPI.StopRecordAudio();
                }
            }
        }





        // this block starts and stops audio recording and processing
        if (isCharacterActive)
        {
            CharacterText.text = stringCharacterText;

            if (!Application.isEditor && stringCharacterText != "" && tempText != stringCharacterText)
            {
                tempText = stringCharacterText;
                SendingChatData("NPC", stringCharacterText);
            }

            // Start recording when the left control is pressed
            /*  if (isKeyPressed)
              {
                  // Start recording audio
                  grpcAPI.StartRecordAudio();
              }


              // Stop recording once left control is released and saves the audio file locally
              if (!isKeyPressed)
              {
                  grpcAPI.StopRecordAudio();
                  // recordingStopLoop = true;
              }*/
            /*

                        if (Input.GetMouseButtonDown(0))
                        {
                            grpcAPI.StartRecordAudio();

                        }
                        if (Input.GetMouseButtonUp(0))
                        {
                            grpcAPI.StopRecordAudio();

                        }


            */
        }


        if (Input.GetKey(KeyCode.R) && Input.GetKey(KeyCode.Equals))
        {
            SceneManager.LoadScene(0);
        }

        if (Input.GetKey(KeyCode.Escape) && Input.GetKey(KeyCode.Equals))
        {
            Application.Quit();
        }

        // if there is some audio in the queue, play it next
        // essentially make a playlist
        if (audioDataList.Count > 0)
        {
            ProcessResponseAudio(audioDataList[0]);
            audioDataList.RemoveAt(0);
        }

        // if any audio is playing, play the talking animation
        if (ResponseAudios.Count > 0)
        {


            if (animationPlaying == false)
            {
                characterAnimator.SetBool("Talk", true);
                // enable animation according to response
                // try talking first, then base it on the response
                animationPlaying = true;

            }
        }
        else
        {


            if (animationPlaying == true)
            {
                characterAnimator.SetBool("Talk", false);
                // deactivate animations to idle
                animationPlaying = false;


            }
        }
    }

    /// <summary>
    /// When the response list has more than one elements, then the audio will be added to a playlist. This function adds individual responses to the list.
    /// </summary>
    /// <param name="getResponseResponse">The getResponseResponse object that will be processed to add the audio and transcript to the playlist</param>
    void ProcessResponseAudio(AudioData audioData)
    {
        if (isCharacterActive)
        {
            string tempString = "";

            if (audioData.resText != null)
                tempString = audioData.resText;

            AudioClip clip = null;

            if (audioData.isFirst)
                clip = grpcAPI.ProcessByteAudioDataToTrimmedAudioClip(audioData.audData, "44100");
            else
                clip = grpcAPI.ProcessByteAudioDataToAudioClip(audioData.audData, "44100");

            if (clip != null)
            {
                ResponseAudios.Add(new ResponseAudio
                {
                    audioClip = clip,
                    audioTranscript = tempString
                });
            }
        }
    }

    /// <summary>
    /// If the playlist is not empty, then it is played.
    /// </summary>
    /// 
    public CrazyMinnow.SALSA.Salsa salsaObject;

    IEnumerator playAudioInOrder()
    {
        // plays audio as soon as there is audio to play
        while (!playingStopLoop)
        {
            // Debug.Log("Response Audio Clip Count: " + ResponseAudioClips.Count);
            if (ResponseAudios.Count > 0)
            {


                // add animation logic here
                //     salsaObject.enabled = true;
                // audioSource.PlayOneShot(ResponseAudios[0].audioClip);

                audioSource.clip = ResponseAudios[0].audioClip;
                audioSource.Play();
                stringCharacterText = ResponseAudios[0].audioTranscript;
                yield return new WaitForSeconds(ResponseAudios[0].audioClip.length);
                ResponseAudios.Remove(ResponseAudios[0]);
            }
            else
                //     salsaObject.enabled = false;
                yield return null;

        }
    }

    void OnApplicationQuit()
    {
        playingStopLoop = true;
    }
}
