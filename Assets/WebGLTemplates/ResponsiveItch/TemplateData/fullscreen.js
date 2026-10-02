(function () {
  "use strict";

  var root = document.documentElement;
  var button = document.getElementById("unity-fullscreen-button");
  var canvas = document.getElementById("unity-canvas");
  var notice = document.getElementById("unity-fullscreen-notice");
  var request = root.requestFullscreen || root.webkitRequestFullscreen;
  var exit = document.exitFullscreen || document.webkitExitFullscreen;
  var noticeTimer;

  function activeElement() {
    return document.fullscreenElement || document.webkitFullscreenElement;
  }

  function showFailure() {
    clearTimeout(noticeTimer);
    notice.textContent = "Fullscreen is unavailable in this browser or embedded view.";
    notice.hidden = false;
    noticeTimer = setTimeout(function () { notice.hidden = true; }, 5000);
  }

  function updateState() {
    var active = !!activeElement();
    var label = active ? "Exit fullscreen" : "Enter fullscreen";
    button.setAttribute("aria-pressed", String(active));
    button.setAttribute("aria-label", label);
    button.title = label;
    notice.hidden = true;
    // Return input to Unity after entering or leaving fullscreen.
    canvas.focus({ preventScroll: true });
  }

  if (!request || !exit) {
    button.disabled = true;
    button.title = "Fullscreen is unsupported by this browser";
    return;
  }

  button.addEventListener("click", function () {
    // Invoke the browser API synchronously inside the user's click. Unity's
    // later update loop must not consume the required transient activation.
    try {
      var result = activeElement() ? exit.call(document) : request.call(root);
      if (result && typeof result.catch === "function") result.catch(showFailure);
    } catch (error) {
      showFailure();
    }
  });
  document.addEventListener("fullscreenchange", updateState);
  document.addEventListener("webkitfullscreenchange", updateState);
  document.addEventListener("fullscreenerror", showFailure);
  document.addEventListener("webkitfullscreenerror", showFailure);
}());
