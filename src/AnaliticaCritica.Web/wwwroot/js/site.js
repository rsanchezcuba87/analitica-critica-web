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

// Clips "Así lo vemos": la animación corre solo mientras el clip se ve en pantalla (ahorra batería),
// el reloj de cada cámara marca la hora real y los contadores suben de a poco, como en vivo.
document.addEventListener("DOMContentLoaded", () => {
    const clips = document.querySelectorAll(".clip");
    if (!clips.length || !("IntersectionObserver" in window)) return;
    if (window.matchMedia("(prefers-reduced-motion: reduce)").matches) return; // escena quieta

    const visibles = new Set();
    const observador = new IntersectionObserver((entradas) => {
        for (const e of entradas) {
            e.target.classList.toggle("clip--activo", e.isIntersecting);
            if (e.isIntersecting) visibles.add(e.target); else visibles.delete(e.target);
        }
    }, { threshold: 0.35 });
    clips.forEach((c) => observador.observe(c));

    // Cada cámara muestra la hora actual con un desfase propio (parecen cámaras distintas).
    const desfases = [0, -7 * 3600, 4 * 3600];
    const dos = (n) => String(n).padStart(2, "0");
    const tic = () => {
        const ahora = Date.now();
        clips.forEach((clip, i) => {
            const hora = clip.querySelector(".clip__hora");
            if (!hora || !visibles.has(clip)) return;
            const d = new Date(ahora + (desfases[i] ?? 0) * 1000);
            hora.textContent = `${dos(d.getHours())}:${dos(d.getMinutes())}:${dos(d.getSeconds())}`;
        });
    };
    tic();
    setInterval(tic, 1000);

    // Contadores: suben 1 cada tanto mientras el clip está visible.
    setInterval(() => {
        visibles.forEach((clip) => {
            const contador = clip.querySelector("[data-contador]");
            if (contador && Math.random() < 0.35) contador.textContent = String(Number(contador.textContent) + 1);
        });
    }, 1500);
});
