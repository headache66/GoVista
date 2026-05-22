const pcc = document.getElementById("profile-card-content");
const cf = document.getElementById("change-form");
const errorbox = document.getElementById("error-box");
const newnick = document.getElementById("change-nick");
const newphonenumber = document.getElementById("change-phone-num");
const currentpassword = document.getElementById("current-password");
const newpassword = document.getElementById("change-password");

const SERVICE_URL = "http://localhost:44352/WebService.asmx";

var userid = document.getElementById(hfUser).value;
var usernick = "";
var userpassword = "";
var useremail = "";
var userphonenum = "";
var userpermission = "";

function callService(method, body, onDone) {
    fetch(`${SERVICE_URL}/${method}`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json; charset=utf-8"
        },
        credentials: "include",
        body: JSON.stringify(body)
    })
        .then(r => {
            if (!r.ok) throw new Error(r.status);
            return r.json();
        })
        .then(data => onDone && onDone(data.d))
        .catch(err => console.error(method, err));
}

//function loadUser() {

//    fetch("http://localhost:44352/WebService.asmx/GetUserById", {
//        method: "POST",
//        headers: {
//            "Content-Type": "application/json"
//        },
//        credentials: "include",
//        body: JSON.stringify({
//            UserId: userid
//        })

//    })
//        .then(r => r.json())
//        .then(r => {
//            CurrentUserInfo(r.d);
//        });
//    alert(1000000000);

//}

function loadUser() {

    fetch("http://localhost:44352/WebService.asmx/GetUserById", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include",
        body: JSON.stringify({
            id: userid
        })
    })
        .then(r => {
            console.log(r);
            return r.json();
        })
        .then(r => {
            console.log(r);
            CurrentUserInfo(r.d);
        })
        .catch(err => {
            console.error(err);
        });

}

//function UpdateUser(id, nick, password, email, phonenum, permission) {

//    fetch("http://localhost:44352/WebService.asmx/UpdateUser", {
//        method: "POST",
//        headers: {
//            "Content-Type": "application/json"
//        },
//        body: JSON.stringify({
//            UserId: id,
//            UserNick: nick,
//            UserPassword: password,
//            UserEmail: email,
//            UserPhoneNum: phonenum,
//            UserPermission: permission
//        })
//    });
//}

function UpdateUser(id, nick, password, email, phonenum, permission) {

    fetch("http://localhost:44352/WebService.asmx/UpdateUser", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            UserId: id,
            UserNick: nick,
            UserPassword: password,
            UserEmail: email,
            UserPhoneNum: phonenum,
            UserPermission: permission
        })
    })


}
function CurrentUserInfo(user) {
    if (user != null) {
        usernick = user.UserNick;
        userpassword = user.UserPassword;
        useremail = user.UserEmail;
        userphonenum = user.UserPhoneNum;
        userpermission = Number(user.UserPermission);
        pcc.innerHTML = `
        <h3>${usernick}</h3>
        <p>Email adress: ${useremail}</p>
        <p>Phone number: ${userphonenum}</p>
        
        `
    }
}

function ChangeUserData() {
    if (newnick.value.trim() !== "") {
         usernick = newnick.value;
    }
    if (newpassword.value.trim() !== "") {
        if (userpassword !== currentpassword.value.trim()) {
            errorbox.innerHTML = "<p>* the current password is wrong </p>";
            return;
        }
        else {
            if (isValidPassword(newpassword.value)) userpassword = newpassword.value;
            else {
                errorbox.innerHTML = "<p>* the password is not valid </p>";
                return;
            }
        }
    }
    if (newphonenumber.value.trim() !== "") {
        if (isValidPhone(newphonenumber.value)) userphonenum = newphonenumber.value;
        else {
            errorbox.innerHTML = "<p>* the phone number is not valid </p>";
            return;
        }
    }
    UpdateUser(userid, usernick, userpassword, useremail, userphonenum, userpermission);
    window.location.reload();
}

function OpenChangeDataForm() {
    pcbut.style.display = "none";
    cf.style.display = "block";
}


loadUser();
const pcbut = document.getElementById("profile-card-but");
cf.style.display = "none";

/* additional functions*/

function isValidPhone(phone) {
    const regex = /^0\d{9}$/;
    return regex.test(phone);
}

function isValidPassword(password) {
    const regex = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[A-Za-z0-9]{6,8}$/;
    return regex.test(password);
}