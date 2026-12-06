-- =====================================================================
-- Script de la base de datos: restaurante "El Sabor de Nidia"
-- ISB-13 Programacion II - Avance 3 (Integracion con MySQL y pruebas)
-- Ejecutar COMPLETO en MySQL Workbench (Ctrl + A y boton del rayito).
-- Ejecutar una sola vez en una base nueva. Si ya existe, NO ejecutar de nuevo.
-- =====================================================================

-- 1. Crear la base si no existe
-- ATENCIÓN: no se borra la base existente. Ejecutar solo para instalación nueva.
CREATE DATABASE IF NOT EXISTS restaurante CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE restaurante;

-- 2. Creacion de tablas (primero las que no dependen de otras)

-- Tabla: usuario (administradores y clientes)
CREATE TABLE usuario (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    nombre_usuario VARCHAR(50) NOT NULL,
    `contraseña` VARCHAR(255) NOT NULL,
    telefono VARCHAR(20) NULL,
    correo VARCHAR(100) NOT NULL,
    rol VARCHAR(20) NOT NULL,
    UNIQUE uk_usuario (nombre_usuario),
    UNIQUE uk_correo (correo)
);

-- Tabla: configuracion (parametros generales del sistema)
CREATE TABLE configuracion (
    id INT AUTO_INCREMENT PRIMARY KEY,
    clave VARCHAR(50) NOT NULL,
    valor VARCHAR(255) NOT NULL,
    descripcion TEXT NULL,
    UNIQUE uk_clave (clave)
);

-- Tabla: categoria_plato (entradas, platos fuertes, postres, bebidas)
CREATE TABLE categoria_plato (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    descripcion TEXT NULL
);

-- Tabla: mesa (mesas del plano del restaurante)
CREATE TABLE mesa (
    id INT AUTO_INCREMENT PRIMARY KEY,
    numero INT NOT NULL,
    capacidad INT NOT NULL,
    forma VARCHAR(20) NOT NULL,
    posicion_x INT NOT NULL,
    posicion_y INT NOT NULL,
    fuera_servicio BOOLEAN NOT NULL DEFAULT FALSE,
    UNIQUE uk_numero_mesa (numero)
);

-- Tabla: plato (menu del restaurante)
CREATE TABLE plato (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    descripcion TEXT NULL,
    precio DECIMAL(10,2) NOT NULL,
    tiempo_preparacion INT NULL,
    disponible BOOLEAN NOT NULL DEFAULT TRUE,
    categoria_id INT NOT NULL,
    UNIQUE uk_nombre_plato (nombre),
    CONSTRAINT fk_plato_categoria FOREIGN KEY (categoria_id)
        REFERENCES categoria_plato (id)
);

-- Tabla: reserva (reservas de clientes sobre las mesas)
CREATE TABLE reserva (
    id INT AUTO_INCREMENT PRIMARY KEY,
    usuario_id INT NOT NULL,
    mesa_id INT NOT NULL,
    fecha DATE NOT NULL,
    hora_inicio TIME NOT NULL,
    hora_fin TIME NOT NULL,
    cantidad_personas INT NOT NULL,
    observaciones TEXT NULL,
    estado VARCHAR(20) NOT NULL DEFAULT 'Confirmada',
    CONSTRAINT fk_reserva_usuario FOREIGN KEY (usuario_id)
        REFERENCES usuario (id),
    CONSTRAINT fk_reserva_mesa FOREIGN KEY (mesa_id)
        REFERENCES mesa (id)
);

-- Tabla: detalle_orden (lineas de pedido asociadas a una reserva)
CREATE TABLE detalle_orden (
    id INT AUTO_INCREMENT PRIMARY KEY,
    reserva_id INT NOT NULL,
    plato_id INT NOT NULL,
    cantidad INT NOT NULL,
    precio_unitario DECIMAL(10,2) NOT NULL,
    CONSTRAINT fk_detalle_reserva FOREIGN KEY (reserva_id)
        REFERENCES reserva (id),
    CONSTRAINT fk_detalle_plato FOREIGN KEY (plato_id)
        REFERENCES plato (id)
);

-- Tabla: factura (se evalua en la entrega final, pero la tabla ya debe existir)
CREATE TABLE factura (
    id INT AUTO_INCREMENT PRIMARY KEY,
    reserva_id INT NOT NULL,
    fecha_emision DATETIME NOT NULL,
    subtotal DECIMAL(10,2) NOT NULL,
    monto_servicio DECIMAL(10,2) NOT NULL,
    monto_iva DECIMAL(10,2) NOT NULL,
    total DECIMAL(10,2) NOT NULL,
    CONSTRAINT fk_factura_reserva FOREIGN KEY (reserva_id)
        REFERENCES reserva (id)
);

-- 3. Datos de prueba (en orden: primero las tablas de las que dependen las demas)

-- 3.1 Usuarios: un administrador y dos clientes
INSERT INTO usuario (nombre, nombre_usuario, `contraseña`, telefono, correo, rol) VALUES
('Administrador General', 'admin',    'Uisil2026',  '8888-0000', 'admin@sabordenidia.com',  'Administrador'),
('Maria Solis',           'cliente1', 'cliente123', '8811-1111', 'cliente1@correo.com',     'Cliente'),
('Jose Mora',             'cliente2', 'cliente123', '8822-2222', 'cliente2@correo.com',     'Cliente');

-- 3.2 Configuracion: nombre, colores, horario, duracion maxima, servicio e IVA
INSERT INTO configuracion (clave, valor, descripcion) VALUES
('nombre_restaurante',   'El Sabor de Nidia', 'Nombre comercial del restaurante'),
('color_disponible',     '#7CC576',           'Color de las mesas disponibles en el plano'),
('color_ocupada',        '#F0AD4E',           'Color de las mesas ocupadas en el plano'),
('color_fuera_servicio', '#D9534F',           'Color de las mesas fuera de servicio'),
('horario_apertura',     '11:00:00',          'Hora de apertura del restaurante'),
('horario_cierre',       '22:00:00',          'Hora de cierre del restaurante'),
('duracion_maxima_min',  '120',               'Duracion maxima de una reserva en minutos'),
('porcentaje_servicio',  '10.00',             'Porcentaje de cobro por servicio'),
('porcentaje_iva',       '13.00',             'Porcentaje de IVA (impuesto de valor agregado)');

-- 3.3 Categorias de plato
INSERT INTO categoria_plato (nombre, descripcion) VALUES
('Entradas',       'Platos para iniciar la comida'),
('Platos fuertes', 'Platos principales del menu'),
('Postres',        'Postres y dulces'),
('Bebidas',        'Bebidas frias y calientes');

-- 3.4 Mesas: al menos 10, de distintas capacidades y formas; una fuera de servicio
INSERT INTO mesa (numero, capacidad, forma, posicion_x, posicion_y, fuera_servicio) VALUES
(1,  4, 'redonda',     120, 100, FALSE),
(2,  2, 'cuadrada',    330, 100, FALSE),
(3,  6, 'rectangular', 540, 100, FALSE),
(4,  4, 'redonda',     120, 260, FALSE),
(5,  2, 'cuadrada',    330, 260, FALSE),
(6,  8, 'rectangular', 540, 260, FALSE),
(7,  4, 'redonda',     120, 420, FALSE),
(8,  2, 'cuadrada',    330, 420, FALSE),
(9,  6, 'rectangular', 540, 420, FALSE),
(10, 4, 'redonda',     330, 580, TRUE);

-- 3.5 Platos: al menos 12 en 4 categorias; uno no disponible
INSERT INTO plato (nombre, descripcion, precio, tiempo_preparacion, disponible, categoria_id) VALUES
('Gazpacho',              'Sopa fria de verduras tradicional',          3500.00, 10, TRUE,  1),
('Nachos con queso',      'Totopos con queso derretido y frijoles',    4200.00, 12, TRUE,  1),
('Ensalada Cesar',        'Lechuga, croutones, queso parmesano',       3900.00, 8,  TRUE,  1),
('Casado con carne',      'Gallo, carne, frijoles, arroz y ensalada',  6500.00, 25, TRUE,  2),
('Pescado entero frito',  'Pescado del dia con tortillas y ensalada',  7800.00, 30, TRUE,  2),
('Pollo al horno',        'Pechuga de pollo horneada con papas',       6200.00, 25, TRUE,  2),
('Pasta Alfredo',         'Fetuccine con salsa cremosa Alfredo',       5900.00, 20, TRUE,  2),
('Arroz con mariscos',    'Arroz cremoso con camaron y calamar',       8200.00, 30, TRUE,  2),
('Tres leches',           'Pastel esponjoso con tres leches',          2800.00, 5,  TRUE,  3),
('Flan casero',           'Flan de caramelo tradicional',              2500.00, 5,  TRUE,  3),
('Brownie con helado',    'Pastel de chocolate con helado de vainilla',3200.00, 8, FALSE, 3),
('Refresco natural',     'Agua de fresca del dia (maracuya o limon)', 1500.00, 3,  TRUE,  4),
('Cafe americano',        'Cafe negro recien hecho',                   1200.00, 5,  TRUE,  4),
('Jugo de naranja',       'Naranja exprimida al momento',              1800.00, 5,  TRUE,  4);

-- 3.6 Reservas: al menos 5; algunas en la misma mesa con rangos distintos.
--     Se usa CURDATE() para que siempre aparezcan en el plano del dia actual.
INSERT INTO reserva (usuario_id, mesa_id, fecha, hora_inicio, hora_fin, cantidad_personas, observaciones, estado) VALUES
(2, 1, CURDATE(),                 '18:00:00', '20:00:00', 4, 'Mesa cerca de la ventana',           'Confirmada'),
(3, 1, CURDATE(),                 '20:30:00', '22:00:00', 2, NULL,                                 'Confirmada'),
(2, 3, CURDATE(),                 '17:00:00', '19:00:00', 6, 'Cumpleanos del cliente',             'Completada'),
(3, 5, DATE_ADD(CURDATE(), INTERVAL 1 DAY), '19:00:00', '21:00:00', 3, 'Sin picante en la comida', 'Confirmada'),
(2, 2, CURDATE(),                 '18:00:00', '19:00:00', 2, 'Reserva cancelada por el cliente',   'Cancelada');

-- 3.7 Ordenes: al menos dos reservas con platos pedidos (precio_unitario del momento)
INSERT INTO detalle_orden (reserva_id, plato_id, cantidad, precio_unitario) VALUES
(3, 4, 1, 6500.00),
(3, 12, 2, 1500.00),
(1, 6, 1, 6200.00),
(1, 9,  1, 2800.00);

-- 3.8 Factura de la reserva completada (RF-23 a RF-26 se evaluan en la sesion 12)
INSERT INTO factura (reserva_id, fecha_emision, subtotal, monto_servicio, monto_iva, total) VALUES
(3, NOW(), 9500.00, 950.00, 1358.50, 11808.50);

-- Verificacion rapida: mostrar las tablas creadas y sus datos
-- SELECT * FROM usuario;
-- SELECT * FROM mesa;
-- SELECT * FROM plato;
-- SELECT * FROM reserva;
-- SELECT * FROM detalle_orden; 