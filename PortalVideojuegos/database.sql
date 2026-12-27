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

-- Comprobación de los usuarios de prueba:
SELECT id, nombre_usuario FROM Usuarios ORDER BY id;

