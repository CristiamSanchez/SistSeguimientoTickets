// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
const imagenes = [
    '/Imagenes/Imagen1.png',
    '/Imagenes/Imagen2.png',
    '/Imagenes/Imagen3.png'
];

const imagenSeleccionada =
    imagenes[Math.floor(Math.random() * imagenes.length)];

document.body.style.backgroundImage =
    `url('${imagenSeleccionada}')`;

document.body.style.backgroundSize = 'cover';
document.body.style.backgroundPosition = 'center';
document.body.style.backgroundRepeat = 'no-repeat';
document.body.style.backgroundAttachment = 'fixed';