// Unity WebGL ↔ React 通信插件
// 这个文件会被 Unity 编译进 WebGL build

mergeInto(LibraryManager.library, {

  // Unity → React: 发送事件
  SendToReact: function (eventNamePtr, dataPtr) {
    var eventName = UTF8ToString(eventNamePtr);
    var data = UTF8ToString(dataPtr);

    // 触发自定义事件，React 端监听这个事件
    var event = new CustomEvent('unityEvent', {
      detail: { type: eventName, data: JSON.parse(data || '{}') }
    });
    window.dispatchEvent(event);
  }

});
