const tb = document.getElementById("tickets-block");
//const SERVICE_URL = "http://localhost:44352/WebService.asmx";

var customerid = document.getElementById(hfCustomer).value;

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

function loadTickets() {

    fetch("http://localhost:44352/WebService.asmx/GetCustomersTickets", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        credentials: "include",
        body: JSON.stringify({
            CustomerId: customerid
        })

    })
        .then(r => r.json())
        .then(r => {
            renderTickets(r.d);
        });
}

function deleteTicket(id) {
    fetch("http://localhost:44352/WebService.asmx/DeleteTicket", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({ TicketId: id })
    });
}


//creating element
function createTicket(ticket) {
    const div = document.createElement("div");
    div.className = "card";

    const date = formatAsmXDate(ticket.Event.EventDate);
    var place = ticket.Event.Place.PlaceCity + ", " + ticket.Event.Place.PlaceAdress;

    div.innerHTML = `
        <div class="img-box">
            <img src="${ticket.Event.EventImage}"/>
        </div>
        <div class="text-box">
            <h4>${ticket.Event.EventName}</h4>
            <p>${date}</p>
            <p>${place}</p>
            <p class="price">${ticket.Event.EventPrice} ₪</p>
            <button class="delete-button" onclick="deleteTicket(${ticket.TicketId})"><i class="fa-regular fa-trash-can"></i></button>
        </div>
    `;

    return div;
}

//rendering

async function renderTickets(tickets) {
    if (tickets != null) tb.innerHTML = '';
    for (const ticket of tickets) {
        tb.appendChild(createTicket(ticket));
    }

}

// start

if (customerid != null) {
    loadTickets();
}

//additional functions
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