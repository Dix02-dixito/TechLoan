const tipoSancion = document.getElementById("Tipo");
const dias = document.getElementById("Dias");

const avisoAdvertencia = document.getElementById("avisoAdvertencia");
const avisoRestriccion = document.getElementById("avisoRestriccion");

function actualizarTipoSancion() {

    const esAdvertencia = tipoSancion.value === "1";
    const esRestriccion = tipoSancion.value === "2";

    dias.disabled = !esRestriccion;
    dias.required = esRestriccion;

    if (!esRestriccion) {
        dias.value = "";
    }

    avisoAdvertencia.classList.toggle("d-none", !esAdvertencia);
    avisoRestriccion.classList.toggle("d-none", !esRestriccion);
}

if (tipoSancion && dias && avisoAdvertencia && avisoRestriccion) {

    tipoSancion.addEventListener("change", actualizarTipoSancion);

    actualizarTipoSancion();
}