//var audioBufferToWav = require('audiobuffer-to-wav');

var MicrophonePlugin = {

  buffer: undefined,

  Init: function () {

    console.log("Init:");
    var audioBufferToWav = require('audiobuffer-to-wav');
    // START - used to read the volume
    document.volume = 0;
    var byteOffset = 0;
    var length = 1024;
    this.buffer = new ArrayBuffer(4 * length);
    document.dataArray = new Float32Array(this.buffer, byteOffset, length);
    // END - used to read the volume

    navigator.getUserMedia = navigator.getUserMedia || navigator.webkitGetUserMedia || navigator.mozGetUserMedia;

    if (navigator.getUserMedia) {

      var constraints = {
        audio: {
          optional: [{
            sourceId: "audioSource"
          }]
        }
      };
      navigator.getUserMedia = (navigator.getUserMedia ||
        navigator.webkitGetUserMedia ||
        navigator.mozGetUserMedia ||
        navigator.msGetUserMedia);
      navigator.getUserMedia(constraints, function (stream) {
        console.log('navigator.getUserMedia successCallback: ', stream);

        document.position = 0;

        document.audioContext = new AudioContext();
        document.tempSize = 1024;
        document.tempArray = new Float32Array(document.tempSize)
        document.analyser = document.audioContext.createAnalyser();
        document.analyser.minDecibels = -90;
        document.analyser.maxDecibels = -10;
        document.analyser.smoothingTimeConstant = 0.85;

        document.mediaRecorder = new MediaRecorder(stream);

        document.source = document.audioContext.createMediaStreamSource(stream);

        document.source.connect(document.analyser);

        document.mediaRecorder.start();
        console.log(document.mediaRecorder.state);

        document.readDataOnInterval = function () {

          if (document.dataArray == undefined) {
            setTimeout(document.readDataOnInterval, 250); //wait to be set
            return;
          }

          document.tempInterval = Math.floor(document.tempSize / document.dataArray.length * 250);

          // read the next chunk after interval
          setTimeout(document.readDataOnInterval, document.tempInterval); //if mic is still active

          if (document.dataArray == undefined) {
            return;
          }

          //read the temp data buffer
          document.analyser.getFloatTimeDomainData(document.tempArray);

          // use the amplitude to get volume
          document.volume = 0;

          var j = (document.position + document.dataArray.length - document.tempSize) % document.dataArray.length;
          for (var i = 0; i < document.tempSize; ++i) {
            document.volume = Math.max(document.volume, Math.abs(document.tempArray[i]));
            document.dataArray[j] = document.tempArray[i];
            j = (j + 1) % document.dataArray.length;
          }
          document.position = (document.position + document.tempSize) % document.dataArray.length;

        };

        document.readDataOnInterval();


      }, function (error) {
        console.error('navigator.getUserMedia errorCallback: ', error);
      });
    }
  },

  mediaRecorder: null,
  audio: null,
  chunks: [],
  startRecording: function () {
    navigator.mediaDevices.getUserMedia({ audio: true })
      .then(function (stream) {
        mediaRecorder = new MediaRecorder(stream);
        chunks = [];

        mediaRecorder.ondataavailable = function (e) {
          chunks.push(e.data);
        }

        mediaRecorder.onstop = function () {
          console.log("Length of chunks array: ", chunks.length);
          console.log("Sample rate: " + stream.getAudioTracks()[0].getSettings().sampleRate);
          console.log("Number of channels: " + stream.getAudioTracks()[0].getSettings().channelCount);

          var audioContext = new (window.AudioContext || window.webkitAudioContext)();
          var blob = new Blob(chunks, { type: 'audio/webm; codecs=opus' });

          var fileReader = new FileReader();
          fileReader.onload = function () {
            var arrayBuffer = this.result;
            audioContext.decodeAudioData(arrayBuffer, function (audioBuffer) {
              var wavBuffer = audioBufferToWav(audioBuffer);
              var binary = '';
              var bytes = new Uint8Array(wavBuffer);
              var len = bytes.byteLength;
              for (var i = 0; i < len; i++) {
                binary += String.fromCharCode(bytes[i]);
              }
              var base64Data = btoa(binary);
              //var base64Data = arrayBufferToBase64(wavBuffer);
              // SendMessage("MicrophoneRecorder", "OnAudioChunksRecorded", base64Data);
              SendMessage("ConvaiGRPCAPI", "OnAudioChunksRecorded", base64Data);
              // consider process audio chunk here
              // base64data is the appropriate audio chunk
            });
          };
          fileReader.readAsArrayBuffer(blob);

          chunks = [];
        }

        mediaRecorder.start();
      });
  },

  returnAudioChunks: function () {
    console.log("Length of chunks array: ", chunks.length);
    var blob = new Blob(chunks, { type: 'audio/webm; codecs=opus' });
    // Send the audio chunks to Unity
    var audioChunksReader = new FileReader();
    audioChunksReader.onload = function () {
      var base64Data = btoa(audioChunksReader.result);
      SendMessage("MicrophoneRecorder", "OnAudioChunksRecorded", base64Data);
    };
    audioChunksReader.readAsBinaryString(blob);
  },

  stopRecording: function () {
    mediaRecorder.stop();
  },

  playRecording: function () {
    audio.play();
  },

  QueryAudioInput: function () {

    console.log("QueryAudioInput");

    document.mMicrophones = [];

    if (!navigator.mediaDevices || !navigator.mediaDevices.enumerateDevices) {
      console.log("enumerateDevices() not supported.");
    } else {
      // List microphones
      navigator.mediaDevices.enumerateDevices()
        .then(function (devices) {
          devices.forEach(function (device) {
            console.log("QueryAudioInput: kind=" + device.kind + " device=", device, " label=" + device.label);
            if (device.kind === 'audioinput') {
              document.mMicrophones.push(device.label);
            }
          });
        })
        .catch(function (err) {
          console.error(err.name + ": " + err.message);
        });
    }
  },

  GetNumberOfMicrophones: function () {
    console.log("GetNumberOfMicrophones");
    var microphones = document.mMicrophones;
    if (microphones == undefined) {
      console.log("GetNumberOfMicrophones", 0);
      return 0;
    }
    console.log("GetNumberOfMicrophones length=" + microphones.length);
    return microphones.length;
  },

  GetMicrophoneDeviceName: function (index) {
    //console.log("GetMicrophoneDeviceName");
    var returnStr = "Not Set";
    var microphones = document.mMicrophones;
    if (microphones != undefined) {
      if (index >= 0 && index < microphones.length) {
        if (microphones[index] != undefined) {
          returnStr = microphones[index];
        }
      }
    }
    console.log("GetMicrophoneDeviceName", returnStr);
    var buffer = _malloc(lengthBytesUTF8(returnStr) + 1);
    writeStringToMemory(returnStr, buffer);
    return buffer;
  },

  GetMicrophoneVolume: function (index) {
    console.log("GetMicrophoneVolume");
    if (document.volume == undefined) {
      return 0;
    }
    console.log("GetMicrophoneVolume", document.volume);
    return document.volume;
  }
};

mergeInto(LibraryManager.library, MicrophonePlugin);
