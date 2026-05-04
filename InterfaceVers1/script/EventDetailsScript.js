const cm = document.getElementById("comments-block");
const rb = document.getElementById("rating-box");

const SERVICE_URL = "http://localhost:44352/WebService.asmx";
const params = new URLSearchParams(window.location.search);

var rating = 0; 

const eventType = params.get("type");
const eventId = params.get("EventId");


var events = null;
var concerts = null;
var qrs = null;

//service connection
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


//load tables


function loadComments() {

    fetch("http://localhost:44352/WebService.asmx/GetCommentsAboutEvent", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include",
        body: JSON.stringify({
            EventId: eventId,
            EventType: eventType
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

    rating += comment.CommentStars;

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
    `;

    return div;
}

//rendering
async function renderComments(comments) {

    rb.style.opacity = 0;
    if (comments != null) cm.innerHTML = '';
    else return;
    for (const comment of comments) {
            
            cm.appendChild(createComment(comment));
            await new Promise(requestAnimationFrame);
    }

    rating = (rating / comments.length);
    setRating(Number(rating.toFixed(1)));
    if (rating === 0) {
        
    }
    if (rating != 0) {
        rb.style.opacity = 1;
    }

}

function setRating(r) {
    rb.innerHTML = `
    <h6>${r}</h6>
    <i class="fa-solid fa-star"></i>`;
    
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

