let href = "https://" + window.location.host;
let errorMessage = "";

setTimeout(function () {
    if (errorMessage) alert(errorMessage);
    $("#loader").css("display", "none");
    errorMessage = "";
}, 10000);

window.addEventListener("error", function () {
    errorMessage = "系統發生錯誤，請稍後再試";
});
