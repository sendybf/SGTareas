// Sistema de Gestión de Tareas - Aplicación Principal
class SGTareasApp {
    constructor() {
        this.currentSection = 'dashboard';
        this.tareas = [];
        this.proyectos = [];
        this.usuarios = [];
        this.init();
    }

    init() {
        this.setupEventListeners();
        this.loadInitialData();
        this.showSection('dashboard');
        this.updateDashboard();
    }

    setupEventListeners() {
        // Navegación
        document.querySelectorAll('.nav-link').forEach(link => {
            link.addEventListener('click', (e) => {
                e.preventDefault();
                const section = link.getAttribute('data-section');
                this.showSection(section);
            });
        });

        // Modales
        document.querySelectorAll('[data-modal]').forEach(button => {
            button.addEventListener('click', (e) => {
                e.preventDefault();
                const modalId = button.getAttribute('data-modal');
                this.showModal(modalId);
            });
        });

        // Cerrar modales
        document.querySelectorAll('.close').forEach(closeBtn => {
            closeBtn.addEventListener('click', () => {
                this.hideAllModals();
            });
        });

        // Cerrar modal al hacer clic fuera
        document.querySelectorAll('.modal').forEach(modal => {
            modal.addEventListener('click', (e) => {
                if (e.target === modal) {
                    this.hideAllModals();
                }
            });
        });

        // Formularios
        document.getElementById('form-nueva-tarea').addEventListener('submit', (e) => {
            e.preventDefault();
            this.crearTarea();
        });

        document.getElementById('form-nuevo-proyecto').addEventListener('submit', (e) => {
            e.preventDefault();
            this.crearProyecto();
        });

        document.getElementById('form-nuevo-usuario').addEventListener('submit', (e) => {
            e.preventDefault();
            this.crearUsuario();
        });

        // Filtros
        document.getElementById('filtro-estado').addEventListener('change', () => {
            this.filtrarTareas();
        });

        document.getElementById('filtro-responsable').addEventListener('change', () => {
            this.filtrarTareas();
        });

        document.getElementById('buscar-tarea').addEventListener('input', () => {
            this.filtrarTareas();
        });
    }

    showSection(sectionName) {
        // Ocultar todas las secciones
        document.querySelectorAll('.section').forEach(section => {
            section.classList.remove('active');
        });

        // Mostrar la sección seleccionada
        document.getElementById(sectionName).classList.add('active');

        // Actualizar navegación
        document.querySelectorAll('.nav-link').forEach(link => {
            link.classList.remove('active');
        });
        document.querySelector(`[data-section="${sectionName}"]`).classList.add('active');

        this.currentSection = sectionName;

        // Cargar datos específicos de la sección
        switch (sectionName) {
            case 'dashboard':
                this.updateDashboard();
                break;
            case 'tareas':
                this.renderTareas();
                break;
            case 'proyectos':
                this.renderProyectos();
                break;
            case 'usuarios':
                this.renderUsuarios();
                break;
        }
    }

    showModal(modalId) {
        document.getElementById(modalId).classList.add('show');
    }

    hideAllModals() {
        document.querySelectorAll('.modal').forEach(modal => {
            modal.classList.remove('show');
        });
    }

    loadInitialData() {
        // Datos de ejemplo para demostración
        this.usuarios = [
            { id: 1, nombre: 'Admin Sistema', correo: 'admin@sgtareas.com', rol: 'Administrador' },
            { id: 2, nombre: 'Juan Pérez', correo: 'juan@empresa.com', rol: 'Usuario' },
            { id: 3, nombre: 'María García', correo: 'maria@empresa.com', rol: 'Usuario' },
            { id: 4, nombre: 'Carlos López', correo: 'carlos@empresa.com', rol: 'Usuario' }
        ];

        this.proyectos = [
            { 
                id: 1, 
                nombre: 'Sistema de Gestión', 
                descripcion: 'Desarrollo del sistema de gestión de tareas',
                tareas: 8,
                completadas: 5
            },
            { 
                id: 2, 
                nombre: 'Aplicación Móvil', 
                descripcion: 'Desarrollo de la aplicación móvil complementaria',
                tareas: 12,
                completadas: 3
            },
            { 
                id: 3, 
                nombre: 'Migración de Datos', 
                descripcion: 'Migración de datos del sistema anterior',
                tareas: 6,
                completadas: 6
            }
        ];

        this.tareas = [
            {
                id: 1,
                titulo: 'Diseñar base de datos',
                descripcion: 'Crear el esquema de la base de datos con todas las tablas necesarias',
                estado: 'Finalizada',
                fechaCreacion: '2024-01-15',
                fechaLimite: '2024-01-20',
                responsable: 'Juan Pérez',
                proyecto: 'Sistema de Gestión'
            },
            {
                id: 2,
                titulo: 'Implementar autenticación',
                descripcion: 'Desarrollar el sistema de login y registro de usuarios',
                estado: 'En Progreso',
                fechaCreacion: '2024-01-18',
                fechaLimite: '2024-01-25',
                responsable: 'María García',
                proyecto: 'Sistema de Gestión'
            },
            {
                id: 3,
                titulo: 'Crear interfaz de usuario',
                descripcion: 'Diseñar y desarrollar la interfaz web del sistema',
                estado: 'Pendiente',
                fechaCreacion: '2024-01-20',
                fechaLimite: '2024-01-30',
                responsable: 'Carlos López',
                proyecto: 'Sistema de Gestión'
            },
            {
                id: 4,
                titulo: 'Configurar servidor',
                descripcion: 'Configurar el servidor de producción para el despliegue',
                estado: 'Pendiente',
                fechaCreacion: '2024-01-22',
                fechaLimite: '2024-01-28',
                responsable: 'Juan Pérez',
                proyecto: 'Sistema de Gestión'
            },
            {
                id: 5,
                titulo: 'Pruebas de integración',
                descripcion: 'Realizar pruebas completas del sistema integrado',
                estado: 'Pendiente',
                fechaCreacion: '2024-01-10',
                fechaLimite: '2024-01-15',
                responsable: 'María García',
                proyecto: 'Aplicación Móvil'
            }
        ];

        // Poblar select de responsables
        this.updateResponsableSelect();
    }

    updateResponsableSelect() {
        const select = document.getElementById('responsable-tarea');
        const filtroSelect = document.getElementById('filtro-responsable');
        
        // Limpiar opciones existentes
        select.innerHTML = '<option value="">Seleccionar responsable</option>';
        filtroSelect.innerHTML = '<option value="">Todos los responsables</option>';
        
        // Agregar usuarios
        this.usuarios.forEach(usuario => {
            if (usuario.rol === 'Usuario' || usuario.rol === 'Administrador') {
                const option1 = new Option(usuario.nombre, usuario.nombre);
                const option2 = new Option(usuario.nombre, usuario.nombre);
                select.appendChild(option1);
                filtroSelect.appendChild(option2);
            }
        });
    }

    updateDashboard() {
        // Estadísticas generales
        const totalTareas = this.tareas.length;
        const tareasCompletadas = this.tareas.filter(t => t.estado === 'Finalizada').length;
        const tareasEnProgreso = this.tareas.filter(t => t.estado === 'En Progreso').length;
        const tareasPendientes = this.tareas.filter(t => t.estado === 'Pendiente').length;

        // Actualizar contadores
        document.getElementById('total-tareas').textContent = totalTareas;
        document.getElementById('tareas-completadas').textContent = tareasCompletadas;
        document.getElementById('tareas-progreso').textContent = tareasEnProgreso;
        document.getElementById('tareas-pendientes').textContent = tareasPendientes;

        // Calcular progreso general
        const progreso = totalTareas > 0 ? Math.round((tareasCompletadas / totalTareas) * 100) : 0;
        document.getElementById('progreso-general').style.width = `${progreso}%`;
        document.getElementById('progreso-texto').textContent = `${progreso}% completado`;

        // Generar alertas
        this.generateAlerts();
    }

    generateAlerts() {
        const alertsContainer = document.getElementById('alerts-list');
        alertsContainer.innerHTML = '';

        // Tareas vencidas
        const today = new Date();
        const tareasVencidas = this.tareas.filter(tarea => {
            const fechaLimite = new Date(tarea.fechaLimite);
            return fechaLimite < today && tarea.estado !== 'Finalizada';
        });

        if (tareasVencidas.length > 0) {
            const alert = document.createElement('div');
            alert.className = 'alert alert-danger';
            alert.innerHTML = `
                <i class="fas fa-exclamation-triangle"></i>
                <span>Tienes ${tareasVencidas.length} tarea(s) vencida(s)</span>
            `;
            alertsContainer.appendChild(alert);
        }

        // Tareas próximas a vencer (próximos 3 días)
        const tresDias = new Date();
        tresDias.setDate(today.getDate() + 3);
        
        const tareasProximasVencer = this.tareas.filter(tarea => {
            const fechaLimite = new Date(tarea.fechaLimite);
            return fechaLimite >= today && fechaLimite <= tresDias && tarea.estado !== 'Finalizada';
        });

        if (tareasProximasVencer.length > 0) {
            const alert = document.createElement('div');
            alert.className = 'alert alert-warning';
            alert.innerHTML = `
                <i class="fas fa-clock"></i>
                <span>${tareasProximasVencer.length} tarea(s) vencen en los próximos 3 días</span>
            `;
            alertsContainer.appendChild(alert);
        }

        // Si no hay alertas
        if (alertsContainer.children.length === 0) {
            alertsContainer.innerHTML = '<p class="text-muted">No hay alertas pendientes</p>';
        }
    }

    crearTarea() {
        const form = document.getElementById('form-nueva-tarea');
        const formData = new FormData(form);
        
        const nuevaTarea = {
            id: this.tareas.length + 1,
            titulo: formData.get('titulo'),
            descripcion: formData.get('descripcion'),
            estado: 'Pendiente',
            fechaCreacion: new Date().toISOString().split('T')[0],
            fechaLimite: formData.get('fechaLimite'),
            responsable: formData.get('responsable'),
            proyecto: formData.get('proyecto') || 'Sin proyecto'
        };

        this.tareas.push(nuevaTarea);
        this.hideAllModals();
        form.reset();
        
        this.showToast('Tarea creada exitosamente', 'success');
        
        if (this.currentSection === 'tareas') {
            this.renderTareas();
        }
        if (this.currentSection === 'dashboard') {
            this.updateDashboard();
        }
    }

    crearProyecto() {
        const form = document.getElementById('form-nuevo-proyecto');
        const formData = new FormData(form);
        
        const nuevoProyecto = {
            id: this.proyectos.length + 1,
            nombre: formData.get('nombre'),
            descripcion: formData.get('descripcion'),
            tareas: 0,
            completadas: 0
        };

        this.proyectos.push(nuevoProyecto);
        this.hideAllModals();
        form.reset();
        
        this.showToast('Proyecto creado exitosamente', 'success');
        
        if (this.currentSection === 'proyectos') {
            this.renderProyectos();
        }
    }

    crearUsuario() {
        const form = document.getElementById('form-nuevo-usuario');
        const formData = new FormData(form);
        
        const nuevoUsuario = {
            id: this.usuarios.length + 1,
            nombre: formData.get('nombre'),
            correo: formData.get('correo'),
            rol: formData.get('rol')
        };

        this.usuarios.push(nuevoUsuario);
        this.updateResponsableSelect();
        this.hideAllModals();
        form.reset();
        
        this.showToast('Usuario creado exitosamente', 'success');
        
        if (this.currentSection === 'usuarios') {
            this.renderUsuarios();
        }
    }

    renderTareas() {
        this.filtrarTareas();
    }

    filtrarTareas() {
        const estadoFiltro = document.getElementById('filtro-estado').value;
        const responsableFiltro = document.getElementById('filtro-responsable').value;
        const busqueda = document.getElementById('buscar-tarea').value.toLowerCase();

        let tareasFiltradas = this.tareas.filter(tarea => {
            const matchEstado = !estadoFiltro || tarea.estado === estadoFiltro;
            const matchResponsable = !responsableFiltro || tarea.responsable === responsableFiltro;
            const matchBusqueda = !busqueda || 
                tarea.titulo.toLowerCase().includes(busqueda) ||
                tarea.descripcion.toLowerCase().includes(busqueda);
            
            return matchEstado && matchResponsable && matchBusqueda;
        });

        const container = document.getElementById('tareas-list');
        container.innerHTML = '';

        if (tareasFiltradas.length === 0) {
            container.innerHTML = '<p class="text-center text-muted">No se encontraron tareas</p>';
            return;
        }

        tareasFiltradas.forEach(tarea => {
            const tareaCard = this.createTareaCard(tarea);
            container.appendChild(tareaCard);
        });
    }

    createTareaCard(tarea) {
        const card = document.createElement('div');
        card.className = `tarea-card ${tarea.estado.toLowerCase().replace(' ', '-')}`;
        
        // Verificar si está vencida
        const today = new Date();
        const fechaLimite = new Date(tarea.fechaLimite);
        const isVencida = fechaLimite < today && tarea.estado !== 'Finalizada';
        
        if (isVencida) {
            card.classList.add('vencida');
        }

        card.innerHTML = `
            <div class="tarea-header">
                <div>
                    <h4 class="tarea-titulo">${tarea.titulo}</h4>
                    <span class="tarea-estado estado-${tarea.estado.toLowerCase().replace(' ', '-')}">${tarea.estado}</span>
                </div>
            </div>
            <p class="tarea-descripcion">${tarea.descripcion}</p>
            <div class="tarea-meta">
                <span><i class="fas fa-user"></i> ${tarea.responsable}</span>
                <span><i class="fas fa-calendar"></i> ${this.formatDate(tarea.fechaLimite)}</span>
            </div>
            <div class="tarea-acciones">
                <button class="btn btn-sm btn-primary" onclick="app.editarTarea(${tarea.id})">
                    <i class="fas fa-edit"></i> Editar
                </button>
                <button class="btn btn-sm btn-success" onclick="app.cambiarEstado(${tarea.id})" 
                        ${tarea.estado === 'Finalizada' ? 'disabled' : ''}>
                    <i class="fas fa-check"></i> ${tarea.estado === 'Pendiente' ? 'Iniciar' : 'Completar'}
                </button>
                <button class="btn btn-sm btn-danger" onclick="app.eliminarTarea(${tarea.id})">
                    <i class="fas fa-trash"></i> Eliminar
                </button>
            </div>
        `;

        return card;
    }

    renderProyectos() {
        const container = document.getElementById('proyectos-list');
        container.innerHTML = '';

        this.proyectos.forEach(proyecto => {
            const proyectoCard = this.createProyectoCard(proyecto);
            container.appendChild(proyectoCard);
        });
    }

    createProyectoCard(proyecto) {
        const card = document.createElement('div');
        card.className = 'proyecto-card';
        
        const progreso = proyecto.tareas > 0 ? Math.round((proyecto.completadas / proyecto.tareas) * 100) : 0;

        card.innerHTML = `
            <div class="proyecto-header">
                <i class="fas fa-folder"></i>
                <h4 class="proyecto-titulo">${proyecto.nombre}</h4>
            </div>
            <p class="proyecto-descripcion">${proyecto.descripcion}</p>
            <div class="proyecto-stats">
                <span><i class="fas fa-tasks"></i> ${proyecto.tareas} tareas</span>
                <span><i class="fas fa-check-circle"></i> ${proyecto.completadas} completadas</span>
            </div>
            <div class="proyecto-progreso">
                <div class="progress-bar">
                    <div class="progress-fill" style="width: ${progreso}%"></div>
                </div>
                <span class="progress-text">${progreso}% completado</span>
            </div>
            <div class="tarea-acciones">
                <button class="btn btn-sm btn-primary" onclick="app.verProyecto(${proyecto.id})">
                    <i class="fas fa-eye"></i> Ver detalles
                </button>
                <button class="btn btn-sm btn-secondary" onclick="app.editarProyecto(${proyecto.id})">
                    <i class="fas fa-edit"></i> Editar
                </button>
            </div>
        `;

        return card;
    }

    renderUsuarios() {
        const tbody = document.getElementById('usuarios-tbody');
        tbody.innerHTML = '';

        this.usuarios.forEach(usuario => {
            const row = document.createElement('tr');
            row.innerHTML = `
                <td>${usuario.nombre}</td>
                <td>${usuario.correo}</td>
                <td><span class="rol-badge rol-${usuario.rol.toLowerCase()}">${usuario.rol}</span></td>
                <td>
                    <button class="btn btn-sm btn-secondary" onclick="app.editarUsuario(${usuario.id})">
                        <i class="fas fa-edit"></i> Editar
                    </button>
                    <button class="btn btn-sm btn-danger" onclick="app.eliminarUsuario(${usuario.id})" 
                            ${usuario.rol === 'Administrador' ? 'disabled' : ''}>
                        <i class="fas fa-trash"></i> Eliminar
                    </button>
                </td>
            `;
            tbody.appendChild(row);
        });
    }

    // Funciones de acción
    cambiarEstado(tareaId) {
        const tarea = this.tareas.find(t => t.id === tareaId);
        if (!tarea) return;

        if (tarea.estado === 'Pendiente') {
            tarea.estado = 'En Progreso';
        } else if (tarea.estado === 'En Progreso') {
            tarea.estado = 'Finalizada';
        }

        this.showToast(`Tarea "${tarea.titulo}" actualizada a ${tarea.estado}`, 'success');
        
        if (this.currentSection === 'tareas') {
            this.renderTareas();
        }
        if (this.currentSection === 'dashboard') {
            this.updateDashboard();
        }
    }

    eliminarTarea(tareaId) {
        if (confirm('¿Estás seguro de que deseas eliminar esta tarea?')) {
            const index = this.tareas.findIndex(t => t.id === tareaId);
            if (index !== -1) {
                const tarea = this.tareas[index];
                this.tareas.splice(index, 1);
                this.showToast(`Tarea "${tarea.titulo}" eliminada`, 'success');
                
                if (this.currentSection === 'tareas') {
                    this.renderTareas();
                }
                if (this.currentSection === 'dashboard') {
                    this.updateDashboard();
                }
            }
        }
    }

    editarTarea(tareaId) {
        this.showToast('Función de edición en desarrollo', 'warning');
    }

    verProyecto(proyectoId) {
        this.showToast('Vista detallada del proyecto en desarrollo', 'warning');
    }

    editarProyecto(proyectoId) {
        this.showToast('Función de edición de proyecto en desarrollo', 'warning');
    }

    editarUsuario(usuarioId) {
        this.showToast('Función de edición de usuario en desarrollo', 'warning');
    }

    eliminarUsuario(usuarioId) {
        const usuario = this.usuarios.find(u => u.id === usuarioId);
        if (!usuario || usuario.rol === 'Administrador') return;

        if (confirm(`¿Estás seguro de que deseas eliminar al usuario "${usuario.nombre}"?`)) {
            const index = this.usuarios.findIndex(u => u.id === usuarioId);
            if (index !== -1) {
                this.usuarios.splice(index, 1);
                this.updateResponsableSelect();
                this.showToast(`Usuario "${usuario.nombre}" eliminado`, 'success');
                
                if (this.currentSection === 'usuarios') {
                    this.renderUsuarios();
                }
            }
        }
    }

    // Utilidades
    formatDate(dateString) {
        const date = new Date(dateString);
        return date.toLocaleDateString('es-ES', {
            year: 'numeric',
            month: 'short',
            day: 'numeric'
        });
    }

    showToast(message, type = 'success') {
        const toastContainer = document.getElementById('toast-container');
        const toast = document.createElement('div');
        toast.className = `toast ${type}`;
        toast.innerHTML = `
            <div style="display: flex; align-items: center; gap: 8px;">
                <i class="fas fa-${type === 'success' ? 'check-circle' : type === 'error' ? 'exclamation-circle' : 'exclamation-triangle'}"></i>
                <span>${message}</span>
            </div>
        `;

        toastContainer.appendChild(toast);

        // Auto-remove after 3 seconds
        setTimeout(() => {
            toast.remove();
        }, 3000);
    }
}

// Inicializar la aplicación cuando el DOM esté listo
document.addEventListener('DOMContentLoaded', () => {
    window.app = new SGTareasApp();
});