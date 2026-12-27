CREATE TABLE IF NOT EXISTS Juegos (
  id INT NOT NULL AUTO_INCREMENT,
  titulo VARCHAR(120) NOT NULL,
  plataforma VARCHAR(50) NOT NULL,
  precio DECIMAL(10,2) NOT NULL,
  caratula VARCHAR(255) NOT NULL,
  PRIMARY KEY (id)
) ENGINE=InnoDB;

INSERT INTO Juegos (titulo, plataforma, precio, caratula) VALUES
  ('EA Sports FC 24', 'PS5', 59.99, 'fc24.jpg'),
  ('Red Dead Redemption 2', 'PC', 39.99, 'rdr2.jpg'),
  ('The Witcher 3', 'Xbox Series X', 29.99, 'witcher3.jpg'),
  ('Cyberpunk 2077', 'PC', 49.99, 'fc24.jpg'),
  ('Elden Ring', 'PS5', 59.99, 'rdr2.jpg'),
  ('Zelda: Tears of the Kingdom', 'Switch', 59.99, 'witcher3.jpg');