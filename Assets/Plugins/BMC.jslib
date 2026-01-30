mergeInto(LibraryManager.library, {

	SendAudioToJS: function (audioName) {	
	
	 window.dispatchReactUnityEvent("SendAudioToJS",UTF8ToString(audioName));
	},
	iframeOpen: function (iframeURL) {	
	
	 window.dispatchReactUnityEvent("iframeOpen",UTF8ToString(iframeURL));
	},
	PauseAudioToJS: function () {	
	
	 window.dispatchReactUnityEvent("PauseAudioToJS");
	},
	ResetScene: function () {	
	
	 window.dispatchReactUnityEvent("ResetScene");
	},

	CourseProgressUpdate : function (levelProgressInteger) {	
	
	 window.dispatchReactUnityEvent("CourseProgressUpdate",levelProgressInteger);
	},

	


});