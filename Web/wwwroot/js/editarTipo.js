const botonEditarTipo = document.getElementById("btnEditarTipo");

botonEditarTipo.addEventListener('click', (e) => {
    let nuevaDesc = document.querySelector("#txtDescTipo").value;
    let id = location.href.split("Ver/")[1];

    window.location.href = `../Editar?id=${id}&descripcion=${nuevaDesc}`;
})

const botonEliminarTipo = document.getElementById("btnEliminarTipo");

botonEliminarTipo.addEventListener('click', (e) => {
    if (confirm("¿Desea eliminar el tipo?") == true) {
        let id = location.href.split("Ver/")[1];

        window.location.href = `../Remove?id=${id}`;
    }
})