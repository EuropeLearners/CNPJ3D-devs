var ConvaiUnityWebGL = {
  convaiClient: null,
  userTextStream: "",
  chatOutputPlaceholder: "Type your message here",

  // call this first - Start()
  initializeConvaiClient: function (apiKey, characterId, enableAudioRecorder, enableAudioPlayer) {

    console.log("Inside initializeConvaiClient");
    console.log("api key: " + UTF8ToString(apiKey) + "\nCharacterID: " + UTF8ToString(characterId));
    console
    this.convaiClient = new convai.ConvaiClient({
      apiKey: UTF8ToString(apiKey),
      characterId: UTF8ToString(characterId),
      enableAudioRecorder: true,
      enableAudioPlayer: false
    });

    this.convaiClient.setResponseCallback(function (response) {

      console.log(response);

      if (response.hasUserQuery()) {
        var transcript = response.getUserQuery();
        console.log(transcript);
        var isFinal = transcript.getIsFinal();
        var transcriptText = transcript.getTextData();

        if (isFinal) {
          this.userTextStream += transcriptText;
          SendMessage("ConvaiGRPCWebAPI", "OnUserResponseRecieved", this.userTextStream);
        }

        this.userTextStream = transcriptText;
        SendMessage("ConvaiGRPCWebAPI", "OnUserResponseRecieved", this.userTextStream);
      }

      if (response.hasAudioResponse()) {
        var audioResponse = response.getAudioResponse();
        var responseText = audioResponse.getTextData();

        // break it down into smaller chunks
        var audioData = audioResponse.getAudioData_asU8();

        var sampleRate = audioResponse.getAudioConfig().getSampleRateHertz();

        console.log(sampleRate);

        var chunkSize = 1024 * 128;

        for (var i = 0, j = 0; i < audioData.length; i += chunkSize, j++) {
          var tempAudioData = audioData.slice(i, i + chunkSize);
          var audioRes = { resText: responseText, audData: Array.from(tempAudioData), isFirst: (i === 0 ? true : false) };
          console.log(audioRes);
          console.log(tempAudioData);
          var dataString = JSON.stringify(audioRes);

          SendMessage("ConvaiGRPCWebAPI", "OnAudioResponseRecieved", dataString);
        }
      }

      if (response.hasActionResponse()) {
        var action = response.getActionResponse().getAction();
        // call unity function with action response
      }
    });
  },

  sendTextChunk: function (text) {
    if (this.convaiClient !== null) {
      this.convaiClient.sendTextChunk(Pointer_stringify(text));
    }
  },

  // start recording
  startAudioChunk: function () {
    if (this.convaiClient !== null) {
      this.convaiClient.startAudioChunk();
    }
  },

  // stop recording
  endAudioChunk: function () {
    if (this.convaiClient !== null) {
      this.convaiClient.endAudioChunk();
    }
  }
};

mergeInto(LibraryManager.library, ConvaiUnityWebGL);