const botonAgregarTipo = document.getElementById("btnAgregarTipo");

botonAgregarTipo.addEventListener('click', (e) => {
    window.location.href = '../Tipo/Add';
})

const botonBuscar = document.querySelector("#btnBuscarTipo");

botonBuscar.addEventListener('click', (e) => {
    let textoBuscar = document.querySelector("#txtBuscarNombre").value;

    window.location.href = `../Tipo/Buscar?nombre=${textoBuscar}`;
})