# Manual de Usuario — CineTicket

## 1. Para clientes

### 1.1 Crear una cuenta
1. Haz clic en **Ingresar** (esquina superior derecha).
2. Ve a la pestaña **Registrarse** y completa tus datos (nombres,
   apellidos, correo y contraseña).
3. Inicia sesión con tu correo y contraseña.

¿Olvidaste tu contraseña? Desde la ventana de inicio de sesión, pulsa
**¿Olvidaste tu contraseña?**; recibirás un código de verificación a tu
correo para restablecerla.

### 1.2 Ver la cartelera y comprar entradas
1. Ve a **Cartelera** para ver las películas en exhibición, con filtros por
   género, idioma o fecha.
2. Elige una película y selecciona la función (día, hora y sala).
3. Selecciona uno o varios asientos en el mapa de la sala (máximo 10 por
   compra). Los asientos ocupados o reservados por otro cliente no se
   pueden seleccionar.
4. Confirma tu selección: la compra queda en estado **Pendiente** durante
   **15 minutos**.
5. Confirma el pago dentro de ese plazo; si no lo haces, los asientos se
   liberan automáticamente para otros clientes.

### 1.3 Ver o cancelar tus compras
1. Ve a **Mis Compras** para ver el historial de boletos comprados.
2. Puedes **cancelar** una compra confirmada si la función aún no se ha
   realizado; los asientos quedan disponibles de inmediato para otros
   clientes.

### 1.4 Asistente virtual
En la esquina inferior derecha de cualquier página encontrarás el ícono
💬. Úsalo para resolver dudas frecuentes sobre compras, cancelaciones,
métodos de pago y horarios, sin necesidad de esperar respuesta humana.

## 2. Para administradores

Inicia sesión con una cuenta que tenga rol **Administrador** para acceder
a las siguientes secciones del menú:

### 2.1 Gestión de catálogo
- **Películas**: crear, editar, activar/desactivar títulos (título,
  sinopsis, duración, clasificación, género, idioma, imagen).
- **Géneros**: administrar la lista de géneros disponibles.
- **Salas**: crear salas y definir su capacidad y tipo (2D/3D, etc.).
- **Funciones**: programar funciones (película + sala + fecha + hora +
  precio de entrada).

### 2.2 Gestión de usuarios
- **Usuarios**: ver, activar/desactivar cuentas de clientes registrados.

### 2.3 Reportes de ventas
1. Ve a **Reportes → Ventas**.
2. Filtra por rango de fechas, película o nombre/correo del cliente.
3. Consulta el total recaudado y el detalle en pantalla (paginado).
4. Exporta el resultado filtrado con los botones:
   - **Exportar Excel** (.xlsx, con fórmula de suma total incluida).
   - **Exportar PDF** (listo para imprimir o archivar).

## 3. Preguntas frecuentes

**¿Qué pasa si dos personas intentan comprar el mismo asiento a la vez?**
El sistema tiene una restricción a nivel de base de datos que garantiza
que un asiento solo puede pertenecer a una venta activa por función; si
dos personas confirman casi simultáneamente, solo la primera transacción
se completa y la segunda recibe un aviso para elegir otro asiento.

**¿Cuánto tiempo tengo para pagar después de elegir mis asientos?**
15 minutos. Pasado ese tiempo, la reserva se cancela automáticamente y
los asientos vuelven a estar disponibles.
