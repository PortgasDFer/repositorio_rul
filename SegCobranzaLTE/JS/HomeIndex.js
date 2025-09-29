let origen2 = document.location.origin;
let prefijo = document.querySelector('base')?.getAttribute('href') || '/';

window.addEventListener('load', () => {
    listarNoticias();
});

function listarNoticias() {
    const getAvisos = async () => {
        const response = await fetch(origen2 + prefijo + '/Home/obtenerConsulta');
        const noticias = await response.json();

        $('#tabla-avisos').DataTable({
            data: noticias,
            scrollY: '600px',
            scrollCollapse: true,
            fixedHeader: true, // Esto fija el <thead>
            columns: [
                {data: 'nControlID'},
                {data : 'Poliza'},
                {data : 'Endoso'},
                {data : 'Recibo'},
                {data : 'Contratante'},
                {data : 'Estatus'},
                {data : 'Vence'},
                {data : 'Llamar'},
                { data: 'Ejecutivo' }
            ]
            ,
            columnDefs: [
                {
                    data: 'nControlID',
                    "targets": [9],
                    render: function (data, type, row) {
                        return '<a href="">  <button class="btn btn-success btn-sm">  <i class="bi bi-box-arrow-up-right"></i> </button></a>';
                    }
                }
               
            ]
            ,
            language: {
                "decimal": "",
                "emptyTable": "No hay información",
                "info": "Mostrando _START_ a _END_ de _TOTAL_ Registros",
                "infoEmpty": "Mostrando 0 to 0 of 0 Registros",
                "infoFiltered": "(Filtrado de _MAX_ total Registros)",
                "infoPostFix": "",
                "thousands": ",",
                "lengthMenu": "Mostrar _MENU_ Registros",
                "loadingRecords": "Cargando...",
                "processing": "Procesando...",
                "search": "Buscar:",
                "zeroRecords": "Sin resultados encontrados",
                "paginate": {
                    "first": "Primero",
                    "last": "Ultimo",
                    "next": "Siguiente",
                    "previous": "Anterior"
                }
            },
            stateSave: true,
            "bDestroy": true
        });
    }
    getAvisos();
}

function borrarAviso(id) {
    Swal.fire({
        title: '¿Está seguro de eliminar la noticia?',
        showDenyButton: true,
        confirmButtonText: 'Si, eliminar',
        denyButtonText: `Cancelar`,
    }).then((result) => {
        if (result.isConfirmed) {
            try {
                fetch(origen2 + prefijo + '/noticias/borrar/' + id, {
                    method: 'PUT'
                }).then(response => response.json())
                    .then(response => {
                        console.log(response);
                        window.location.reload();
                    });

            } catch (error) {
                Swal.fire(error, '', 'info');
            }
        } else if (result.isDenied) {
            Swal.fire('No ha pasado nada', '', 'info')
        }
    });
}


function mostrarSeccion(id) {
    // Ocultar todas
    document.querySelectorAll('section').forEach(function (sec) {
        if (sec.id !== id) {
            sec.classList.remove('active');
        }
    });

    // Mostrar con delay para dar efecto
    setTimeout(() => {
        const nueva = document.getElementById(id);
        nueva.classList.add('active');
    }, 50); // pequeño delay para que se note el cambio
}

function funcionAlert(tipoAlert) {
    document.getElementById("ModalAlert").style.display = "block";
}


$(function () {
    // 6 create an instance when the DOM is ready
    $('#jstree').jstree();
    // 7 bind to events triggered on the tree
    $('#jstree').on("changed.jstree", function (e, data) {
        console.log(data.selected);
    });
    // 8 interact with the tree - either way is OK
    //$('button').on('click', function () {
    //    $('#jstree').jstree(true).select_node('child_node_1');
    //    $('#jstree').jstree('select_node', 'child_node_1');
    //    $.jstree.reference('#jstree').select_node('child_node_1');
    //});
});
