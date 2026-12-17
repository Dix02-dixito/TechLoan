const foto = document.getElementById("Foto");
const vistaPrevia = document.getElementById("vistaPrevia");
const contenedorFoto = document.getElementById("contenedorFoto");
const quitarFoto = document.getElementById("quitarFoto");

const danoNuevo = document.getElementById("DanoNuevo");
const afectaFuncionamiento = document.getElementById("DanoAfectaFuncionamiento");
const avisoMantenimiento = document.getElementById("avisoMantenimiento");

let urlFoto = null;

function limpiarVistaPrevia() {

    if (urlFoto) {
        URL.revokeObjectURL(urlFoto);
        urlFoto = null;
    }

    vistaPrevia.removeAttribute("src");
    contenedorFoto.classList.add("d-none");
}

if (foto && vistaPrevia && contenedorFoto && quitarFoto) {

    foto.addEventListener("change", function () {

        limpiarVistaPrevia();

        const archivo = foto.files[0];

        if (!archivo) {
            return;
        }

        const formatos = ["image/jpeg", "image/png"];

        if (!formatos.includes(archivo.type)) {

            alert("solo se permiten imagenes jpg, jpeg y png");
            foto.value = "";
            return;
        }

        if (archivo.size > 5 * 1024 * 1024) {

            alert("la fotografia no debe superar los 5 mb");
            foto.value = "";
            return;
        }

        urlFoto = URL.createObjectURL(archivo);
        vistaPrevia.src = urlFoto;
        contenedorFoto.classList.remove("d-none");
    });

    quitarFoto.addEventListener("click", function () {

        foto.value = "";
        limpiarVistaPrevia();
    });
}

function actualizarAviso() {

    const mostrar = danoNuevo.checked && afectaFuncionamiento.checked;

    avisoMantenimiento.classList.toggle("d-none", !mostrar);
}

if (danoNuevo && afectaFuncionamiento && avisoMantenimiento) {

    danoNuevo.addEventListener("change", actualizarAviso);
    afectaFuncionamiento.addEventListener("change", actualizarAviso);

    actualizarAviso();
}