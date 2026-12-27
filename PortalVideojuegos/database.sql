CREATE DATABASE IF NOT EXISTS portal_videojuegos
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE portal_videojuegos;

CREATE TABLE IF NOT EXISTS Usuarios (
  id INT NOT NULL AUTO_INCREMENT,
  nombre_usuario VARCHAR(50) NOT NULL,
  password VARCHAR(255) NOT NULL,
  PRIMARY KEY (id),
  CONSTRAINT uq_usuarios_nombre_usuario UNIQUE (nombre_usuario)
) ENGINE=InnoDB;

INSERT INTO Usuarios (nombre_usuario, password)
VALUES ('admin', '1234'), ('usuario1', 'abcd')
ON DUPLICATE KEY UPDATE password = VALUES(password);

CREATE TABLE IF NOT EXISTS Juegos (
  id INT NOT NULL AUTO_INCREMENT,
  titulo VARCHAR(120) NOT NULL,
  plataforma VARCHAR(50) NOT NULL,
  precio DECIMAL(10,2) NOT NULL,
  caratula VARCHAR(255) NOT NULL,
  PRIMARY KEY (id)
) ENGINE=InnoDB;

-- Los identificadores fijos permiten ejecutar el script varias veces sin duplicar juegos.
INSERT INTO Juegos (id, titulo, plataforma, precio, caratula) VALUES
  (1, 'EA Sports FC 24', 'PS5', 59.99, 'fc24.jpg'),
  (2, 'Red Dead Redemption 2', 'PC', 39.99, 'rdr2.jpg'),
  (3, 'The Witcher 3', 'Xbox Series X', 29.99, 'witcher3.jpg'),
  (4, 'Cyberpunk 2077', 'PC', 49.99, 'cyberpunk.png'),
  (5, 'Elden Ring', 'PS5', 59.99, 'eldenring.png'),
  (6, 'Zelda: Tears of the Kingdom', 'Switch', 59.99, 'zelda.png')
ON DUPLICATE KEY UPDATE titulo = VALUES(titulo), plataforma = VALUES(plataforma),
  precio = VALUES(precio), caratula = VALUES(caratula);

-- Comprobación:
SELECT id, nombre_usuario FROM Usuarios ORDER BY id;
SELECT id, titulo, plataforma, precio FROM Juegos ORDER BY id;
