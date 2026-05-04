const slider = document.getElementById("slider");
const SERVICE_URL = "http://localhost:44352/WebService.asmx";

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
        /*.then(() => onDone && onDone())*/
        .then(data => onDone && onDone(data.d))
        .catch(err => console.error(method, err));
}


//load tables
//function loadECQ() {

//    fetch("http://localhost:44352/WebService.asmx/GetRelevantECQ", {
//        method: "POST",
//        headers: {
//            "Content-Type": "application/json"
//        },
//        credentials: "include"
//    })
//        .then(r => r.json())
//        .then(r => {
//            renderEvents(r.d);
//        })
//}

function loadEvents() {

    return fetch("http://localhost:44352/WebService.asmx/GetTheEvents", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include"
    })
        .then(r => r.json())
        .then(r => {
            renderEvents(r.d);
            return r.d;
        })
}
function loadConcerts() {

    return fetch("http://localhost:44352/WebService.asmx/GetTheConcerts", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include"
    })
        .then(r => r.json())
        .then(r => {
            renderConcerts(r.d);
            return r.d;
        })
}
function loadQRs() {
    return fetch("http://localhost:44352/WebService.asmx/GetTheQuestRooms", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include"
    })
        .then(r => r.json())
        .then(r => {
            renderQRs(r.d);
            return r.d;
        })
}




//creating element
function createEvent(event) {
    const div = document.createElement("div");
    div.className = "slider-card slide-animation-left";

    const date = formatAsmXDate(event.EventDate);

    div.innerHTML = `
        <h4>${event.EventName}</h4>
        <div class="date-price-box">
            <p>${date}
            </p>
            <p>Price: ${event.EventPrice} ₪</p>
        </div>
        <p class="description">${ShorterDescription(event.EventDescription)}</p>
        <img src="${event.EventImage}"/>
        <a href='EventDetails.aspx?EventId=${event.EventId}&type=event'>Read More</a>
    `;

    return div;
}
function createConcert(concert) {
    const div = document.createElement("div");
    div.className = "slider-card slide-animation-left";

    const date = formatAsmXDate(concert.EventDate);

    div.innerHTML = `
        <h4>${concert.EventName}</h4>
        <div class="date-price-box">
            <p>${date}</p>
            <p>Price: ${concert.EventPrice} ₪</p>
        </div>
        <p class="description">${ShorterDescription(concert.EventDescription)}</p>
        <img src="${concert.EventImage}"/>
        <a href='EventDetails.aspx?EventId=${concert.EventId}&type=concert'>Read More</a>
    `;

    return div;
}
function createQR(qr) {
    const div = document.createElement("div");
    div.className = "slider-card slide-animation-left";

    const date = formatAsmXDate(qr.EventDate);

    //const date = qr.EventDate;

    div.innerHTML = `
        <h4>${qr.EventName}</h4>
        <div class="date-price-box">
            <p>${date}</p>
            <p>Price: ${qr.EventPrice} ₪</p>
        </div>
        <p class="description">${ShorterDescription(qr.EventDescription)}</p>
        <img src="${qr.EventImage}"/>
        <a href='EventDetails.aspx?EventId=${qr.EventId}&type=qr'>Read More</a>
    `;

    return div;
}


//rendering

 function renderEvents(events) {
     for (i = 0; i < events.length; i++) {
        if ((DateToInt(events[i].EventDate) > Date.now())&&(DateToInt(events[i].EventDate) < Date.now() + 604800000)) {
            slider.appendChild(createEvent(events[i]));

        }
    }
}

 function renderConcerts(concerts) {
    for (i = 0; i < concerts.length; i++) {
        if ((DateToInt(concerts[i].EventDate) > Date.now()) && (DateToInt(concerts[i].EventDate) < Date.now() + 604800000)) {
            slider.appendChild(createConcert(concerts[i]));
        }
    }
}

 function renderQRs(qrs) {
    for (i = 0; i < qrs.length; i++) {
        if ((DateToInt(qrs[i].EventDate) > Date.now()) && (DateToInt(qrs[i].EventDate) < Date.now() + 604800000)) {
            slider.appendChild(createQR(qrs[i]));
        }
     }
}




// start
//loadECQ();
//loadEvents();
//loadConcerts();
//loadQRs();
//ShowCards(1);

var timer;
let index = 0;
const slides = document.getElementsByClassName("slider-card");

async function runAll() {
    await loadEvents();
    await loadConcerts();
    await loadQRs();
    ShowSlides(index);
}

runAll();



//slider



function MoveSlider(i) {
    if (i < 0) {
        for (a = 0; a < slides.length; a++) {
            restartAnimationLeft(slides[a]);
        }      
    }
    else {
        for (a = 0; a < slides.length; a++) {
            restartAnimationRight(slides[a]);
        }      
    }
    ShowSlides(index += i);
}
function ShowSlides(n) {
    let i;
    for (i = 0; i < slides.length; i++) {
        slides[i].style.display = "none";
    }
    if (n > (slides.length - 3)) { n = 0; index = 0; }
    if (n < 0) { n = (slides.length - 3); index = (slides.length - 3); }
    for (i = 0; i < slides.length; i++) {
        slides[i].classList.remove("central");
    }
    slides[n].style.display = "block";
    slides[n + 1].style.display = "block";
    slides[n + 1].classList.add("central");
    slides[n + 2].style.display = "block";

    clearTimeout(timer);
    timer = setTimeout(() => MoveSlider(1), 4000);
}

//additional functions

function restartAnimationLeft(element) {
    element.classList.remove("slide-animation-left");
    element.classList.remove("slide-animation-right");
    void element.offsetWidth; 
    element.classList.add("slide-animation-left");
}
function restartAnimationRight(element) {
    element.classList.remove("slide-animation-right");
    element.classList.remove("slide-animation-left");
    void element.offsetWidth; 
    element.classList.add("slide-animation-right");
}

function DateToInt(date) {
    let str = date.replace(/\D/g, "");
    return Number(str);
}

function formatAsmXDate(asmxDate) {
    if (!asmxDate) return "";

    const ms = parseInt(asmxDate.replace(/[^0-9]/g, ""), 10);

    if (isNaN(ms)) return "";

    const d = new Date(ms);

    const dd = String(d.getDate()).padStart(2, "0");
    const mm = String(d.getMonth() + 1).padStart(2, "0");
    const yy = String(d.getFullYear()).slice(-2);

    const hh = String(d.getHours()).padStart(2, "0");
    const min = String(d.getMinutes()).padStart(2, "0");

    return `${dd}.${mm}.${yy} ${hh}:${min}`;
}


function ShorterDescription(str) {
    if (str.length == 150 || str.length > 150) {
        str = str.slice(0, 150) + "...";
    }
    return str;
}