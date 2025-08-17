console.log("cliente.js cargado correctamente");

$('#modalCliente').on('hidden.bs.modal', function () {
    $(this).find('form').trigger('reset');
});


$(document).ready(function () {
    console.log("DOM listo, cargando clientes...");
    cargarTablaClientes();

    // Evento para nuevo cliente - Bootstrap 5 compatible
    document.getElementById("btnNuevo").addEventListener("click", function () {
        document.getElementById("formCliente").reset();
        document.getElementById("clienteId").value = '';
        document.getElementById("modalTitle").textContent = 'Nuevo Cliente';

        const modal = new bootstrap.Modal(document.getElementById("modalCliente"));
        modal.show();
    });

    // ...
});


function cargarTablaClientes() {
    console.log("Cargando clientes...");
    $.ajax({
        url: '/Api/ClientesApi/todos', // Cambiado a endpoint que muestra todos
        type: 'GET',
        success: function (clientes) {
            let html = '';
            clientes.forEach(function (cliente, index) {
                html += `
                    <tr>
                        <td>${index + 1}</td>
                        <td>${cliente.nombres}</td>
                        <td>${cliente.cedula_RUC}</td>
                        <td>${cliente.telefono}</td>
                        <td>${cliente.email}</td>
                        <td>
                            <button class="btn btn-outline-success btn-sm" onclick="editarCliente(${cliente.id})">Editar</button>
                            ${cliente.isDelete? // Cambiado a isDelete
                        `<button class="btn btn-outline-danger btn-sm" onclick="eliminarCliente(${cliente.id})">Eliminar</button>` :
                        '<span class="text-muted">No eliminable</span>'}
                        </td>
                    </tr>
                `;
            });
            $('#tablaClientes tbody').html(html);
        },
        error: function (error) {
            console.error('Error al cargar clientes:', error);
        }
    });
}

function editarCliente(id) {
    // Resetear completamente el formulario primero
    $('#formCliente')[0].reset();

    $.ajax({
        url: `/api/ClientesApi/${id}`,
        type: 'GET',
        success: function (cliente) {
            // Llenar los campos con los datos actuales del cliente
            $('#clienteId').val(cliente.id);
            $('#nombres').val(cliente.nombres);
            $('#email').val(cliente.email);
            $('#telefono').val(cliente.telefono);
            $('#direccion').val(cliente.direccion);
            $('#cedulaRuc').val(cliente.cedula_RUC);

            // Asegurar que el checkbox refleje el valor actual de la BD
            $('#isDelete').prop('checked', cliente.isDelete); // Nota: isDelete (con d)

            $('#modalTitle').text('Editar Cliente');
            $('#modalCliente').modal('show');
        },
        error: function (error) {
            console.error('Error al cargar cliente:', error);
            mostrarMensaje('Error al cargar datos del cliente', 'danger');
        }
    });
}

function guardarCliente() {
    const cliente = {
        Id: $('#clienteId').val() || 0,
        Nombres: $('#nombres').val(),
        Email: $('#email').val(),
        Telefono: $('#telefono').val(),
        Direccion: $('#direccion').val(),
        Cedula_RUC: $('#cedulaRuc').val(),
        isDelete: $('#isDelete').is(':checked')
        // Eliminamos el envío de fechas desde el cliente
    };

    if (!cliente.Nombres || !cliente.Email || !cliente.Telefono || !cliente.Cedula_RUC) {
        mostrarMensaje('Por favor complete todos los campos requeridos', 'danger');
        return;
    }

    const metodo = cliente.Id ? 'PUT' : 'POST';
    const url = cliente.Id ? `/api/ClientesApi/${cliente.Id}` : '/api/ClientesApi';

    $.ajax({
        url: url,
        type: metodo,
        contentType: 'application/json',
        data: JSON.stringify(cliente),
        success: function (response) {
            $('#modalCliente').modal('hide');
            cargarTablaClientes();
            mostrarMensaje(cliente.Id ? 'Cliente actualizado correctamente' : 'Cliente creado correctamente', 'success');
        },
        error: function (xhr) {
            let mensaje = 'Error al guardar';
            if (xhr.responseJSON) {
                if (xhr.responseJSON.errors) {
                    mensaje += ': ' + Object.values(xhr.responseJSON.errors).join(', ');
                } else if (xhr.responseJSON.title) {
                    mensaje += ': ' + xhr.responseJSON.title;
                }
            }
            mostrarMensaje(mensaje, 'danger');
            console.error('Error detallado:', xhr.responseJSON || xhr);
        }
    });
}

function eliminarCliente(id) {
    if (confirm('¿Está seguro de marcar este cliente como eliminado?')) {
        // Cambiado a PUT para eliminación lógica
        $.ajax({
            url: `/api/ClientesApi/${id}/eliminar`,
            type: 'PUT',
            success: function () {
                cargarTablaClientes();
                mostrarMensaje('Cliente Eliminado con exito', 'success');
            },
            error: function (xhr) {
                console.error('Error al eliminar:', xhr.responseJSON);
                mostrarMensaje('Error al eliminar: ' +
                    (xhr.responseJSON?.title || xhr.statusText), 'danger');
            }
        });
    }
}

function mostrarMensaje(texto, tipo) {
    // Eliminar mensajes anteriores si existen
    $('.alert-notification').remove();

    // Crear el nuevo mensaje
    const alerta = `
    <div class="alert-notification alert alert-${tipo} alert-dismissible fade show" role="alert" 
         style="position: fixed; top: 20px; right: 20px; z-index: 9999; min-width: 300px;">
        ${texto}
        <button type="button" class="close" data-dismiss="alert" aria-label="Close">
            <span aria-hidden="true">&times;</span>
        </button>
    </div>`;

    // Agregar al body y auto-eliminar después de 3 segundos
    $('body').append(alerta);

    setTimeout(() => {
        $('.alert-notification').alert('close');
    }, 3000);

    // Cerrar modal al hacer click en Cancelar
    $('#modalCliente .btn-secondary').click(function () {
        $('#modalCliente').modal('hide');
    });

    // Limpiar el formulario cuando se cierra el modal
    $('#modalCliente').on('hidden.bs.modal', function () {
        $(this).find('form')[0].reset();
    });

}
