const form = document.querySelector("#form");
const bishInput = document.querySelector("#bish");
const boshInput = document.querySelector("#bosh");
const rangeInput = document.querySelector("#range");
const outputList = document.querySelector("#outputList");
const validationMsg = document.querySelector("#validationMsg");


form.addEventListener("submit", e => {
    e.preventDefault();
    const bish = parseInt(bishInput.value);
    const bosh = parseInt(boshInput.value);
    const range = parseInt(rangeInput.value);

    if (isNaN(bish) || isNaN(bosh) || isNaN(range) || bish <= 0 || bosh <= 0 || range <= 0){
        validationMsg.classList.remove("d-none");
        bishInput.classList.add("border-danger");
        boshInput.classList.add("border-danger");
        rangeInput.classList.add("border-danger");
        return
    } else {
        validationMsg.classList.add("d-none");
        bishInput.classList.remove("border-danger");
        boshInput.classList.remove("border-danger");
        rangeInput.classList.remove("border-danger");
    }

    outputList.innerHTML = "";

    for(let i = 1; i <= range; i++){
        let liElement = document.createElement("li");
        liElement.classList.add("col-6", "bg-secondary", "m-1", "p-1", "text-center", "text-light");
        if (i % bish == 0 && i % bosh == 0) {
          liElement.innerText = "Bish-Bosh";
          liElement.classList.replace("bg-secondary", "bg-success");
        } else if (i % bish == 0) {
          liElement.innerText = "Bish";
          liElement.classList.replace("bg-secondary", "bg-primary");
        } else if (i % bosh == 0) {
          liElement.innerText = "Bosh";
          liElement.classList.replace("bg-secondary", "bg-info");
        } else {
          liElement.innerText = i;
        } 
        liElement.style.animationDelay = `${i * 0.1}s`;
        outputList.appendChild(liElement);
    }

    form.reset();
})