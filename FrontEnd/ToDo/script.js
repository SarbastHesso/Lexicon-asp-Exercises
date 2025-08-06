const form = document.querySelector("#form");
const input = document.querySelector("#formInput");
const inputValidator = document.querySelector("#inputValidator");

const list = document.querySelector("#list");
const todo = document.querySelector("#todoItem");

let todoList = [
    {id:"1", text:"Fisk", completed:false},
    {id:"2", text:"Salt", completed:false},
    {id:"3", text:"Banan", completed:false},
    {id:"4", text:"Kyckling", completed:false}
];

form.addEventListener("submit", (e) => {
    e.preventDefault();

    let value;
    if (input.value != ""){
        value = input.value;
        inputValidator.classList.add("d-none");
        let newTodo = {
            id: Date.now().toString(),
            text: value,
            completed: false
        }
        todoList.unshift(newTodo);
    } else {
        inputValidator.classList.remove("d-none");
    }
    form.reset();
    displayTodos(todoList);
})

const displayTodos = (todoList) => {
    list.innerHTML = "";
    todoList.forEach(todo => {
        let todoHtml;
        if (todo.completed){
            todoHtml = `
            <div class="todo-group completed" id="${todo.id}">
                <h5 class="todo text-capitalize" id="todo">${todo.text}</h5>
                <button class="delete-btn" id="deleteBtn">x</button>
            </div>
            `;
        } else {
            todoHtml = `
            <div class="todo-group" id="${todo.id}">
                <h5 class="todo text-capitalize" id="todo">${todo.text}</h5>
                <button class="delete-btn" id="deleteBtn">x</button>
            </div>
            `;
        }
        list.innerHTML += todoHtml;
    });
}

const toggleCompleted = (todo) => {
    todoList.forEach(e => {
        if (e.id === todo.id){
            e.completed = !e.completed
        } 
        displayTodos(todoList);
    })
}

const deleteTodo = (todo) => {
    let todoToDelete = todoList.find(e => e.id === todo.id);
    if (todoToDelete.completed === true){
        todoList = todoList.filter((e) => e.id !== todo.id);
        displayTodos(todoList);
    }
}

list.addEventListener ("click", e => {
    e.preventDefault();
    let todo = e.target.parentNode;
    if (e.target.tagName === "H5"){
        toggleCompleted(todo);
    }
    if (e.target.tagName === "BUTTON"){
        deleteTodo(todo)
    }
})

displayTodos(todoList);