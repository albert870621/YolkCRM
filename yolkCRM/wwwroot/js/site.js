// Sticky Navigation Menu Js
let nav = document.querySelector("nav");
let href = window.location.host === "localhost:44300" ? "" : window.location.origin + "/yolkCRM";
var errorMessage = "";
let val;
window.onload = function () {
    CheckToken();
    Particles.init({
        selector: ".background"
    });
};

function Popup(url) {
    $.ajax({
        method: "GET",
        url: url
    }).done(function (data) {
        $("#PopupModalBody").html(data);
        //    var myModal = document.getElementById("PopupModal");
        //    myModal.show();
    }).fail(function (error) {
        console.log(error);
    })
}
function CheckToken() {
    var token = sessionStorage.getItem("token");
    if (token == null) {
        window.location.href = href + "/Home/Login";

    }
}

//function AccountData(url, Data) {
//    $.ajax({
//        method: "GET",
//        url: url
//    }).done(function (data) {
//        $("#PopupModalBody").html(data);
//        $("#name").Text(Data.Name);
//        $("#unit").Text(Data.Unit);
//        $("#mail").Text(Data.Email);
//        $("#role").Text(Data.Role);
//        $("#isenable").Text(Data.IsEnable);
//    }).fail(function (error) {
//        console.log(error);
//    })
//}

var particles = Particles.init({
    selector: ".background",
    color: ["#03dac6", "#ff0266", "#000000"],
    connectParticles: true,
    responsive: [
        {
            breakpoint: 768,
            options: {
                color: ["#faebd7", "#03dac6", "#ff0266"],
                maxParticles: 43,
                connectParticles: false
            }
        }
    ]
});

//window.onscroll = function () {
//    if (document.documentElement.scrollTop > 20) {
//        nav.classList.add("sticky");
//    }
//    else {
//        nav.classList.remove("sticky");
//    }
//}

// Side Navigation Menu Js
//let body = document.querySelector("body");
//let navBar = document.querySelector(".navbar");
//let menuBtn = document.querySelector(".menu-btn");
//let cancelBtn = document.querySelector(".cancel-btn");

//menuBtn.onclick = function () {
//    navBar.classList.add("active");
//    menuBtn.style.opacity = "0";
//    menuBtn.style.pointerEvents = "none";
//    body.style.overflowX = "hidden";
//}

//cancelBtn.onclick = function () {
//    navBar.classList.remove("active");
//    menuBtn.style.opacity = "1";
//    menuBtn.style.pointerEvents = "auto";
//    body.style.overflowX = "auto";
//}

// Side Navigation Bar Close While We click On Navigation Links

//let navLinks = document.querySelectorAll(".menu li a");
//for (var i = 0; i < navLinks.length; i++) {
//    navLinks[i].addEventListener("click", function () {
//        navBar.classList.remove("active");
//        menuBtn.style.opacity = "1";
//        menuBtn.style.pointerEvents = "auto";
//    });
//}


