const botonAgregarTipo = document.getElementById("btnAgregarPlanta");

botonAgregarTipo.addEventListener('click', (e) => {
    window.location.href = '../Planta/Add';
})

const botonBuscar = document.querySelector("#btnBuscarPlanta");

botonBuscar.addEventListener('click', (e) => {
    let opcionElegida = document.querySelector("#selectOpcionBuscador").value;

    switch (opcionElegida) {
        case "ambiente":
            let ambienteBuscar = document.querySelector("#selectAmbiente").value;
            window.location.href = `../Planta/BuscarPorAmbiente?ambiente=${ambienteBuscar}`;
            break;
        case "altura":
            let alturaMaxBuscar = document.querySelector("#txtBuscarAlturaMaxima").value;
            let alturaMinBuscar = document.querySelector("#txtBuscarAlturaMinima").value;
            window.location.href = `../Planta/BuscarPorAltura?alturaMax=${alturaMaxBuscar}&alturaMin=${alturaMinBuscar}`;
            break;
        case "tipo":
            let selectTipo = document.querySelector("#selectTipo").value;
            window.location.href = `../Planta/BuscarPorTipo?idTipo=${selectTipo}`;
            break;
        default:
            let textoBuscar = document.querySelector("#txtBuscarNombre").value;
            window.location.href = `../Planta/BuscarPorNombre?nombre=${textoBuscar}`;
    }
})