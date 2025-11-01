-- 1 - CRIAR O BANCO
CREATE DATABASE programacao_do_zero;

-- USAR O BANCO
USE programacao_do_zero;

-- CRIAR TABELA USUARIO
CREATE TABLE usuario (
	id INT NOT NULL AUTO_INCREMENT,
	nome VARCHAR(50) NOT NULL,
	sobrenome VARCHAR(150) NOT NULL,
	telefone VARCHAR(15) NOT NULL,
	EMAIL VARCHAR(50) NOT NULL,
	genero VARCHAR(30) NOT NULL,
	senha VARCHAR(30) NOT NULL,
	PRIMARY KEY (id)
);

-- CRIAR TABELA ENDERECO
CREATE TABLE endereco (
id INT NOT NULL AUTO_INCREMENT,
rua VARCHAR(250) NOT NULL,
numero VARCHAR(30) NOT NULL,
bairro VARCHAR(150) NOT NULL,
cidade VARCHAR(250) NOT NULL,
complemento VARCHAR(150) NULL,
cep VARCHAR(9) NOT NULL,
estado VARCHAR(2) NOT NULL,
PRIMARY KEY (id)
);

--ALTERAR TABELA ENDERECO
ALTER TABLE endereco ADD usuario_id INT NOT NULL;

--ADICIONARA CHAVE ESTRANGEIRA
ALTER TABLE endereco ADD CONSTRAINT FK_usuario FOREIGN KEY (USUARIO_ID) REFERENCES USUARIO(ID);

--INSERIR USUARIO
INSERT INTO usuario
(nome, sobrenome, telefone, email, genero, senha)
VALUES
('Samuel', 'Bueno', '4444-5555', 'samuelg@gmail.com', 'Masculino', '12345')

INSERT INTO usuario
(nome, sobrenome, telefone, email, genero, senha)
VALUES
('Davi Andolpho', 'Grossi', '4444-5555', 'davi@gmail.com', 'Masculino', '54321')


--SELECIONAR TODOS OS USUARIOS
SELECT * FROM usuario;

-- SELECIONAR UM USUARIO ESPECIFICO
SELECT * FROM usuario WHERE email = 'davi@gmail.com';

-- ALTERAR USUARIO
UPDATE usuario SET email = 'samuelgrossi@hotmail.com' WHERE id = 3;

-- EXCLUIR USUARIO
DELETE FROM usuario WHERE id = 4
DELETE FROM usuario WHERE id IN (2,3); -- DELETA ENTRE OS ID 2 E 3
DELETE FROM usuario WHERE id > 3; -- DELETA OS MAIORES QUE 3
DELETE FROM usuario WHERE id >= 3; -- DELETA O 3 E MAIORES QUE 3
