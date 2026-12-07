// Menú desplegable en celulares: abre/cierra y actualiza aria-expanded
// (aria-expanded le avisa a los lectores de pantalla si el menú está abierto).
document.addEventListener("DOMContentLoaded", () => {
    const boton = document.querySelector(".menu-boton");
    const menu = document.getElementById("menu-principal");
    if (!boton || !menu) return;

    const cerrar = () => {
        boton.setAttribute("aria-expanded", "false");
        menu.classList.remove("abierto");
    };

    boton.addEventListener("click", () => {
        const abierto = boton.getAttribute("aria-expanded") === "true";
        boton.setAttribute("aria-expanded", String(!abierto));
        menu.classList.toggle("abierto", !abierto);
    });

    // Cerrar al elegir una opción o al presionar Escape
    menu.addEventListener("click", (e) => { if (e.target.closest("a")) cerrar(); });
    document.addEventListener("keydown", (e) => { if (e.key === "Escape") cerrar(); });
});
