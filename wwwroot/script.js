// URLs base de la API
const API_GROUPS_URL = '/api/PAYPADGroups';
const API_CONNECTIONS_URL = '/api/PAYPADConnections';

// Elementos del DOM
const groupForm = document.getElementById('groupForm');
const connectionForm = document.getElementById('connectionForm');
const groupsTableBody = document.querySelector('#groupsTable tbody');
const connectionsTableBody = document.querySelector('#connectionsTable tbody');
const grupoIdSelect = document.getElementById('grupoId');
const filterGroupIdSelect = document.getElementById('filterGroupId');
const loadConnectionsBtn = document.getElementById('loadConnectionsBtn');
const clearGroupBtn = document.getElementById('clearGroupBtn');
const clearConnectionBtn = document.getElementById('clearConnectionBtn');

// Cargar datos iniciales al iniciar
document.addEventListener('DOMContentLoaded', async () => {
    await loadGroups();
    await loadGroupsForSelects();
    
    // Agregar event listeners para los botones de mostrar/ocultar contraseñas
    document.querySelectorAll('.toggle-password').forEach(button => {
        button.addEventListener('click', togglePasswordVisibility);
    });
});

// Manejar el envío del formulario de grupos
groupForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    await saveGroup();
});

// Manejar el envío del formulario de conexiones
connectionForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    await saveConnection();
});

// Manejar la carga de conexiones por grupo
loadConnectionsBtn.addEventListener('click', loadConnections);

// Manejar limpiar formularios
clearGroupBtn.addEventListener('click', () => clearForm('group'));
clearConnectionBtn.addEventListener('click', () => clearForm('connection'));

// Función para mostrar/ocultar contraseñas
function togglePasswordVisibility(event) {
    const button = event.target;
    const targetId = button.getAttribute('data-target');
    const passwordField = document.getElementById(targetId);
    
    if (passwordField.type === 'password') {
        passwordField.type = 'text';
        button.textContent = 'Ocultar';
        button.classList.add('showing');
    } else {
        passwordField.type = 'password';
        button.textContent = 'Mostrar';
        button.classList.remove('showing');
    }
}

// Función para mostrar/ocultar contraseñas en la tabla
function toggleTablePasswordVisibility(event) {
    const button = event.target;
    const connectionId = button.getAttribute('data-connection-id');
    const passwordType = button.getAttribute('data-password-type');
    
    const passwordSpan = document.getElementById(`password-${connectionId}-${passwordType}`);
    
    if (button.textContent === 'Mostrar') {
        // Mostrar la contraseña
        passwordSpan.textContent = passwordSpan.getAttribute('data-password');
        button.textContent = 'Ocultar';
        button.classList.add('showing');
    } else {
        // Ocultar la contraseña
        passwordSpan.textContent = '••••••••';
        button.textContent = 'Mostrar';
        button.classList.remove('showing');
    }
}

// Cargar todos los grupos
async function loadGroups() {
    try {
        const response = await fetch(API_GROUPS_URL);
        const groups = await response.json();
        
        displayGroups(groups);
    } catch (error) {
        console.error('Error al cargar grupos:', error);
        alert('Error al cargar los grupos');
    }
}

// Mostrar grupos en la tabla
function displayGroups(groups) {
    groupsTableBody.innerHTML = '';
    
    groups.forEach(group => {
        const row = document.createElement('tr');
        row.innerHTML = `
            <td>${group.nombreGrupo}</td>
            <td>${group.descripcion || ''}</td>
            <td>${group.conexiones ? group.conexiones.length : 0}</td>
            <td class="actions">
                <button class="edit-btn" onclick="editGroup(${group.id})">Editar</button>
                <button class="delete-btn" onclick="deleteGroup(${group.id})">Eliminar</button>
            </td>
        `;
        groupsTableBody.appendChild(row);
    });
}

// Cargar grupos para los selects
async function loadGroupsForSelects() {
    try {
        const response = await fetch(API_GROUPS_URL);
        const groups = await response.json();
        
        // Limpiar selects
        grupoIdSelect.innerHTML = '<option value="">Seleccione un grupo</option>';
        filterGroupIdSelect.innerHTML = '<option value="">Todos los grupos</option>';
        
        // Llenar selects
        groups.forEach(group => {
            const option = document.createElement('option');
            option.value = group.id;
            option.textContent = group.nombreGrupo;
            
            grupoIdSelect.appendChild(option.cloneNode(true));
            filterGroupIdSelect.appendChild(option);
        });
    } catch (error) {
        console.error('Error al cargar grupos para selects:', error);
        alert('Error al cargar los grupos para los formularios');
    }
}

// Guardar o actualizar grupo
async function saveGroup() {
    try {
        const group = getGroupFromForm();
        
        if (!group.nombreGrupo) {
            alert('El nombre del grupo es obligatorio');
            return;
        }
        
        let response;
        if (group.id) {
            // Actualizar grupo existente
            response = await fetch(`${API_GROUPS_URL}/${group.id}`, {
                method: 'PUT',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(group)
            });
        } else {
            // Crear nuevo grupo
            response = await fetch(API_GROUPS_URL, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(group)
            });
        }
        
        if (response.ok) {
            clearForm('group');
            loadGroups();
            loadGroupsForSelects();
            alert(group.id ? 'Grupo actualizado correctamente' : 'Grupo guardado correctamente');
        } else {
            throw new Error('Error al guardar el grupo');
        }
    } catch (error) {
        console.error('Error al guardar grupo:', error);
        alert('Error al guardar el grupo');
    }
}

// Obtener datos del formulario de grupo
function getGroupFromForm() {
    return {
        id: document.getElementById('groupId').value ? parseInt(document.getElementById('groupId').value) : null,
        nombreGrupo: document.getElementById('nombreGrupo').value,
        descripcion: document.getElementById('descripcionGrupo').value
    };
}

// Editar grupo
async function editGroup(id) {
    try {
        const response = await fetch(`${API_GROUPS_URL}/${id}`);
        const group = await response.json();
        
        document.getElementById('groupId').value = group.id;
        document.getElementById('nombreGrupo').value = group.nombreGrupo;
        document.getElementById('descripcionGrupo').value = group.descripcion || '';
        
        // Scroll al formulario
        document.querySelector('.section').scrollIntoView({ behavior: 'smooth' });
    } catch (error) {
        console.error('Error al cargar grupo para editar:', error);
        alert('Error al cargar el grupo para editar');
    }
}

// Eliminar grupo
async function deleteGroup(id) {
    if (!confirm('¿Está seguro de que desea eliminar este grupo y todas sus conexiones?')) {
        return;
    }
    
    try {
        const response = await fetch(`${API_GROUPS_URL}/${id}`, {
            method: 'DELETE'
        });
        
        if (response.ok) {
            loadGroups();
            loadGroupsForSelects();
            alert('Grupo eliminado correctamente');
        } else {
            throw new Error('Error al eliminar el grupo');
        }
    } catch (error) {
        console.error('Error al eliminar grupo:', error);
        alert('Error al eliminar el grupo');
    }
}

// Cargar conexiones (todas o filtradas por grupo)
async function loadConnections() {
    try {
        const groupId = filterGroupIdSelect.value;
        let url = API_CONNECTIONS_URL;
        
        if (groupId) {
            url = `${API_CONNECTIONS_URL}/ByGroup/${groupId}`;
        }
        
        const response = await fetch(url);
        const connections = await response.json();
        
        displayConnections(connections);
    } catch (error) {
        console.error('Error al cargar conexiones:', error);
        alert('Error al cargar las conexiones');
    }
}

// Mostrar conexiones en la tabla
function displayConnections(connections) {
    connectionsTableBody.innerHTML = '';
    
    connections.forEach(connection => {
        const row = document.createElement('tr');
        row.innerHTML = `
            <td>${connection.grupo ? connection.grupo.nombreGrupo : 'N/A'}</td>
            <td>${connection.nombreMaquina}</td>
            <td>${connection.teamViewerId || ''}</td>
            <td>${connection.anyDeskId || ''}</td>
            <td>${connection.rustDeskId || ''}</td>
            <td>${connection.ip || ''}</td>
            <td>
                <div class="password-display">
                    <span class="password-label">TV:</span>
                    <span id="password-${connection.id}-tv" data-password="${connection.teamViewerPassword || ''}">••••••••</span>
                    <button class="toggle-table-password small-btn" data-connection-id="${connection.id}" data-password-type="tv">Mostrar</button>
                </div>
                <div class="password-display">
                    <span class="password-label">AD:</span>
                    <span id="password-${connection.id}-ad" data-password="${connection.anyDeskPassword || ''}">••••••••</span>
                    <button class="toggle-table-password small-btn" data-connection-id="${connection.id}" data-password-type="ad">Mostrar</button>
                </div>
                <div class="password-display">
                    <span class="password-label">RD:</span>
                    <span id="password-${connection.id}-rd" data-password="${connection.rustDeskPassword || ''}">••••••••</span>
                    <button class="toggle-table-password small-btn" data-connection-id="${connection.id}" data-password-type="rd">Mostrar</button>
                </div>
                <div class="password-display">
                    <span class="password-label">ER:</span>
                    <span id="password-${connection.id}-er" data-password="${connection.claveEscritorioRemoto || ''}">••••••••</span>
                    <button class="toggle-table-password small-btn" data-connection-id="${connection.id}" data-password-type="er">Mostrar</button>
                </div>
            </td>
            <td class="actions">
                <button class="edit-btn" onclick="editConnection(${connection.id})">Editar</button>
                <button class="delete-btn" onclick="deleteConnection(${connection.id})">Eliminar</button>
            </td>
        `;
        connectionsTableBody.appendChild(row);
    });
    
    // Agregar event listeners para los botones de mostrar/ocultar contraseñas en la tabla
    document.querySelectorAll('.toggle-table-password').forEach(button => {
        button.addEventListener('click', toggleTablePasswordVisibility);
    });
}

// Guardar o actualizar conexión
async function saveConnection() {
    try {
        const connection = getConnectionFromForm();
        
        if (!connection.grupoId || !connection.nombreMaquina) {
            alert('El grupo y el nombre de la máquina son obligatorios');
            return;
        }
        
        // Crear el objeto en el formato correcto
        const connectionData = {
            id: connection.id,
            grupoId: connection.grupoId,
            nombreMaquina: connection.nombreMaquina,
            teamViewerId: connection.teamViewerId,
            teamViewerPassword: connection.teamViewerPassword,
            anyDeskId: connection.anyDeskId,
            anyDeskPassword: connection.anyDeskPassword,
            rustDeskId: connection.rustDeskId,
            rustDeskPassword: connection.rustDeskPassword,
            ip: connection.ip,
            claveEscritorioRemoto: connection.claveEscritorioRemoto
        };
        
        let response;
        if (connection.id) {
            // Actualizar conexión existente
            response = await fetch(`${API_CONNECTIONS_URL}/${connection.id}`, {
                method: 'PUT',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(connectionData)
            });
        } else {
            // Crear nueva conexión (id debe ser null o no incluido)
            delete connectionData.id;
            response = await fetch(API_CONNECTIONS_URL, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(connectionData)
            });
        }
        
        if (response.ok) {
            clearForm('connection');
            loadConnections();
            alert(connection.id ? 'Conexión actualizada correctamente' : 'Conexión guardada correctamente');
        } else {
            const errorText = await response.text();
            console.error('Error response:', errorText);
            throw new Error('Error al guardar la conexión: ' + errorText);
        }
    } catch (error) {
        console.error('Error al guardar conexión:', error);
        alert('Error al guardar la conexión: ' + error.message);
    }
}

// Obtener datos del formulario de conexión
function getConnectionFromForm() {
    return {
        id: document.getElementById('connectionId').value ? parseInt(document.getElementById('connectionId').value) : null,
        grupoId: parseInt(document.getElementById('grupoId').value),
        nombreMaquina: document.getElementById('nombreMaquina').value,
        teamViewerId: document.getElementById('teamViewerId').value,
        teamViewerPassword: document.getElementById('teamViewerPassword').value,
        anyDeskId: document.getElementById('anyDeskId').value,
        anyDeskPassword: document.getElementById('anyDeskPassword').value,
        rustDeskId: document.getElementById('rustDeskId').value,
        rustDeskPassword: document.getElementById('rustDeskPassword').value,
        ip: document.getElementById('ip').value,
        claveEscritorioRemoto: document.getElementById('claveEscritorioRemoto').value
    };
}

// Editar conexión
async function editConnection(id) {
    try {
        const response = await fetch(`${API_CONNECTIONS_URL}/${id}`);
        const connection = await response.json();
        
        document.getElementById('connectionId').value = connection.id;
        document.getElementById('grupoId').value = connection.grupoId;
        document.getElementById('nombreMaquina').value = connection.nombreMaquina;
        document.getElementById('teamViewerId').value = connection.teamViewerId || '';
        document.getElementById('teamViewerPassword').value = connection.teamViewerPassword || '';
        document.getElementById('anyDeskId').value = connection.anyDeskId || '';
        document.getElementById('anyDeskPassword').value = connection.anyDeskPassword || '';
        document.getElementById('rustDeskId').value = connection.rustDeskId || '';
        document.getElementById('rustDeskPassword').value = connection.rustDeskPassword || '';
        document.getElementById('ip').value = connection.ip || '';
        document.getElementById('claveEscritorioRemoto').value = connection.claveEscritorioRemoto || '';
        
        // Agregar event listeners para los botones de mostrar/ocultar contraseñas
        document.querySelectorAll('.toggle-password').forEach(button => {
            button.addEventListener('click', togglePasswordVisibility);
        });
        
        // Scroll al formulario
        document.querySelectorAll('.section')[2].scrollIntoView({ behavior: 'smooth' });
    } catch (error) {
        console.error('Error al cargar conexión para editar:', error);
        alert('Error al cargar la conexión para editar');
    }
}

// Eliminar conexión
async function deleteConnection(id) {
    if (!confirm('¿Está seguro de que desea eliminar esta conexión?')) {
        return;
    }
    
    try {
        const response = await fetch(`${API_CONNECTIONS_URL}/${id}`, {
            method: 'DELETE'
        });
        
        if (response.ok) {
            loadConnections();
            alert('Conexión eliminada correctamente');
        } else {
            throw new Error('Error al eliminar la conexión');
        }
    } catch (error) {
        console.error('Error al eliminar conexión:', error);
        alert('Error al eliminar la conexión');
    }
}

// Limpiar formulario
function clearForm(formType) {
    if (formType === 'group') {
        groupForm.reset();
        document.getElementById('groupId').value = '';
    } else if (formType === 'connection') {
        connectionForm.reset();
        document.getElementById('connectionId').value = '';
        
        // Restablecer todos los campos de contraseña a tipo password
        document.querySelectorAll('.password-field').forEach(field => {
            field.type = 'password';
        });
        
        // Restablecer todos los botones de mostrar/ocultar
        document.querySelectorAll('.toggle-password').forEach(button => {
            button.textContent = 'Mostrar';
            button.classList.remove('showing');
        });
    }
}