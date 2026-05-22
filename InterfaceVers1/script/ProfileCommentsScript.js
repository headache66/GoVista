const cm = document.getElementById("comments-block");
//const SERVICE_URL = "http://localhost:44352/WebService.asmx";

var userid = document.getElementById(hfUser).value;

//service connection
//function callService(method, body, onDone) {
//    fetch(`${SERVICE_URL}/${method}`, {
//        method: "POST",
//        headers: {
//            "Content-Type": "application/json; charset=utf-8"
//        },
//        credentials: "include",
//        body: JSON.stringify(body)
//    })
//        .then(r => {
//            if (!r.ok) throw new Error(r.status);
//            return r.json();
//        })
//        .then(data => onDone && onDone(data.d))
//        .catch(err => console.error(method, err));
//}


function loadComments() {

    fetch("http://localhost:44352/WebService.asmx/GetUsersComments", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include",
        body: JSON.stringify({
            UserId : userid
        })
        
    })
        .then(r => r.json())
        .then(r => {
            renderComments(r.d);
        });
}


//creating element
function createComment(comment) {
    const div = document.createElement("div");
    div.className = "card";

    const date = formatAsmXDate(comment.CommentDate);



    let stars = "<div class='stars'>";

    for (a = 0; a < comment.CommentStars; a++) {
        stars += "<i class='fa-solid fa-star'></i>";
    }

    for (b = 0; b < (5 - comment.CommentStars); b++) {
        stars += "<i class='fa-regular fa-star'></i>";
    }

    stars += "</div>";

    div.innerHTML = `
        <div class="user-date-box">
            <div class="user">
                <i class="fa-solid fa-circle-user"></i>
                <div class="h-box"><h4>${comment.User.UserNick}</h4></div>
            </div>
            <p>${date}</p>
        </div>
        ` + stars + `
        <p class="content">${comment.CommentContent}</p>
        <p class="event">« ${comment.Event.EventName} »</p>
    `;

    return div;
}

//rendering
async function renderComments(comments) {
    if (comments != null) cm.innerHTML = '';
    for (const comment of comments) {
            cm.appendChild(createComment(comment));
            await new Promise(requestAnimationFrame);
    }
}



// start
loadComments();



//additional functions
function formatAsmXDate(asmxDate) {
    if (!asmxDate) return "";

    const ms = parseInt(asmxDate.replace(/[^0-9]/g, ""), 10);

    if (isNaN(ms)) return "";

    const d = new Date(ms);

    const dd = String(d.getDate()).padStart(2, "0");
    const mm = String(d.getMonth() + 1).padStart(2, "0");
    const yy = String(d.getFullYear()).slice(-2);


    return `${dd}.${mm}.${yy}`;
}

