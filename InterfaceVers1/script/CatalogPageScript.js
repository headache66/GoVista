const firstColumn = document.getElementById("c-1");
const secondColumn = document.getElementById("c-2");
const thirdColumn = document.getElementById("c-3");
const SERVICE_URL = "http://localhost:44352/WebService.asmx";

var events = null;
var concerts = null;
var qrs = null;



let height1 = 0;
let height2 = 0;
let height3 = 0;

const ro = new ResizeObserver(entries => {
    for (const entry of entries) {
        if (entry.target === firstColumn) {
            height1 = entry.contentRect.height;
        }
        if (entry.target === secondColumn) {
            height2 = entry.contentRect.height;
        }
        if (entry.target === thirdColumn) {
            height3 = entry.contentRect.height;
        }
    }
});

ro.observe(firstColumn);
ro.observe(secondColumn);
ro.observe(thirdColumn);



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
function loadEvents() {

    fetch("http://localhost:44352/WebService.asmx/GetTheEvents", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include"
    })
        .then(r => r.json())
        .then(r => {
            renderEvents(r.d); 
        })
}
function loadConcerts() {

    fetch("http://localhost:44352/WebService.asmx/GetTheConcerts", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include"
    })
        .then(r => r.json())
        .then(r => {
            renderConcerts(r.d); 
        })
}
function loadQRs() {

    fetch("http://localhost:44352/WebService.asmx/GetTheQuestRooms", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include"
    })
        .then(r => r.json())
        .then(r => {
            renderQRs(r.d); 
        })
}


//creating element
function createEvent(event) {
    const div = document.createElement("div");
    div.className = "card";

    const date = formatAsmXDate(event.EventDate);

    div.innerHTML = `
        <h4>${event.EventName}</h4>
        <div class="date-price-box">
            <p>${date}</p>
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
    div.className = "card";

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
    div.className = "card";

    const date = formatAsmXDate(qr.EventDate);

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
async function renderEvents(events) {
    if (events.length < 4) {
        firstColumn.appendChild(createEvent(events[0]));
        secondColumn.appendChild(createEvent(events[1]));
        thirdColumn.appendChild(createEvent(events[2]));
    }
    else
    {
        for (const event of events) {
            CompareColumns().appendChild(createEvent(event));
            await new Promise(requestAnimationFrame);
        }
    }
    
}

async function renderConcerts(concerts) {
    if (concerts.length < 4) {
        firstColumn.appendChild(createConcert(concerts[0]));
        secondColumn.appendChild(createConcert(concerts[1]));
        thirdColumn.appendChild(createConcert(concerts[2]));
    }
    else
    { 
        for (const concert of concerts) {
            CompareColumns().appendChild(createConcert(concert));
            await new Promise(requestAnimationFrame);
        }
    }
}

async function renderQRs(qrs) {
    if (qrs.length < 4) {
        firstColumn.appendChild(createQR(qrs[0]));
        secondColumn.appendChild(createQR(qrs[1]));
        thirdColumn.appendChild(createQR(qrs[2]));
    }
    else {
        for (const qr of qrs) {
            CompareColumns().appendChild(createQR(qr));
            await new Promise(requestAnimationFrame);
        }
    }
}
    

// start
loadEvents();
loadConcerts();
loadQRs();

//sorting by events/concerts/qrs


document.getElementById('eventBtn').addEventListener('click', () => {
    clearColumns();
    loadEvents();
});

document.getElementById('concertBtn').addEventListener('click', () => {
    clearColumns();
    loadConcerts();
});

document.getElementById('qrBtn').addEventListener('click', () => {
    clearColumns();
    loadQRs();
});


//additional functions
function clearColumns() {
    firstColumn.innerHTML = '';
    secondColumn.innerHTML = '';
    thirdColumn.innerHTML = '';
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


function CompareColumns() {
    if (height1 < height2 || height1 == height2) {
        if (height1 < height3 || height1 == height3) {
            return firstColumn;
        }
    }
    if (height2 < height1 || height2 == height1) {
        if (height2 < height3 || height2 == height3) {
            return secondColumn;
        }
    }
    if (height3 < height1 || height1 == height3) {
        if (height3 < height2 || height2 == height3) {
            return thirdColumn;
        }
    }
    return thirdColumn;
}

function ShorterDescription( str) {
    if (str.length == 200 || str.length > 200) {
        str = str.slice(0, 200) + " ...";
    }
    return str;
}