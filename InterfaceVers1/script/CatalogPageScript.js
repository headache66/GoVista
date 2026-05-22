const firstColumn = document.getElementById("c-1");
const secondColumn = document.getElementById("c-2");
const thirdColumn = document.getElementById("c-3");

const si = document.getElementById("search-input");

const SERVICE_URL = "http://localhost:44352/WebService.asmx";

let height1 = 0;
let height2 = 0;
let height3 = 0;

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
function loadEvents(keyword) {

    fetch("http://localhost:44352/WebService.asmx/GetTheEvents", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include"
    })
        .then(r => r.json())
        .then(r => {
            renderEvents(r.d, keyword); 
        })
}
function loadConcerts(keyword) {

    fetch("http://localhost:44352/WebService.asmx/GetTheConcerts", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include"
    })
        .then(r => r.json())
        .then(r => {
            renderConcerts(r.d, keyword); 
        })
}
function loadQRs(keyword) {

    fetch("http://localhost:44352/WebService.asmx/GetTheQuestRooms", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include"
    })
        .then(r => r.json())
        .then(r => {
            renderQRs(r.d, keyword); 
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
async function renderEvents(events, keyword) {
    if (keyword !== "") {
        events = SelectEventsByKeyword(events, keyword);
    }

    for (const event of events) {
        CompareColumns().appendChild(createEvent(event));
        await new Promise(requestAnimationFrame);
    }
}

async function renderConcerts(concerts, keyword) {
    if (keyword !== "") {
        concerts = SelectEventsByKeyword(concerts, keyword);
    } 

    for (const concert of concerts) {
        CompareColumns().appendChild(createConcert(concert));
        await new Promise(requestAnimationFrame);
    } 
}

async function renderQRs(qrs, keyword) {
    if (keyword !== "") {
        console.log(qrs);
        qrs = SelectEventsByKeyword(qrs, keyword);
    }

    for (const qr of qrs) {
        CompareColumns().appendChild(createQR(qr));
        await new Promise(requestAnimationFrame);
    }
}
    

// start
loadEvents("");
loadConcerts("");
loadQRs("");


//sorting by events/concerts/qrs

document.getElementById('eventBtn').addEventListener('click', () => {
    clearColumns();
    loadEvents("");
});

document.getElementById('concertBtn').addEventListener('click', () => {
    clearColumns();
    loadConcerts("");
});

document.getElementById('qrBtn').addEventListener('click', () => {
    clearColumns();
    loadQRs("");
});

//searching by keyword

document.getElementById('search-button').addEventListener('click', () => {
    clearColumns();
    loadEvents(si.value.trim());
    loadConcerts(si.value.trim());
    loadQRs(si.value.trim());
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

    const columns = [
        firstColumn,
        secondColumn,
        thirdColumn
    ];

    return columns.reduce((shortest, current) =>
        current.offsetHeight < shortest.offsetHeight
            ? current
            : shortest
    );
}

function ShorterDescription( str) {
    if (str.length == 200 || str.length > 200) {
        str = str.slice(0, 200) + " ...";
    }
    return str;
}

function SelectEventsByKeyword(array, keyword) {
    if (!keyword || keyword.trim() === "") {
        return array;
    }

    keyword = keyword.toLowerCase();

    return array.filter(item =>
        item &&
        item.EventName.toLowerCase().includes(keyword)
    );
}