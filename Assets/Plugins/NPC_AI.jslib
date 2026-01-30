mergeInto(LibraryManager.library, {

	
	
	SendingChatData: function (who,what) {		
		window.dispatchReactUnityEvent("SendingChatData",UTF8ToString(who),UTF8ToString(what));
	},
	SendingNPCStatus: function (isTrue) {		
		 window.dispatchReactUnityEvent("SendingNPCStatus",UTF8ToString(isTrue));
	},

});