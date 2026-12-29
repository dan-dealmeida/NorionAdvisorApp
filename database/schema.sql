-- NorionAdvisorApp - MySQL Schema
-- Reconstructed from the application's Dapper queries and domain models
-- for local development and evaluation.

CREATE DATABASE IF NOT EXISTS `norion`
  DEFAULT CHARACTER SET utf8mb4
  DEFAULT COLLATE utf8mb4_unicode_ci;

USE `norion`;

-- Partner users authenticated into the advisor portal
CREATE TABLE IF NOT EXISTS `Usuario` (
    `idPessoas` INT NOT NULL AUTO_INCREMENT,
    `nome` VARCHAR(150) NOT NULL,
    `idEmpresas` INT NOT NULL,
    `Email` VARCHAR(255) NOT NULL,
    `SenhaCalculadora` VARCHAR(255) NOT NULL,
    PRIMARY KEY (`idPessoas`),
    UNIQUE KEY `uq_usuario_email` (`Email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Companies / CNPJs associated with each partner account
CREATE TABLE IF NOT EXISTS `empresa` (
    `ID_CNPJ` INT NOT NULL AUTO_INCREMENT,
    `idEmpresas` INT NOT NULL,
    `NomeEmpresa` VARCHAR(200) NOT NULL,
    `CNPJ` VARCHAR(20) NOT NULL,
    `semIE?` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '1 = Isento / Sem Inscricao Estadual, 0 = Contribuinte com IE',
    `sigla` CHAR(2) NOT NULL COMMENT 'Brazilian state code (UF), e.g., SC, SP, PR',
    PRIMARY KEY (`ID_CNPJ`),
    UNIQUE KEY `uq_empresa_cnpj` (`CNPJ`),
    KEY `idx_empresa_idempresas` (`idEmpresas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Multi-level decision tree powering the dynamic hardware quiz
-- Leaf nodes set `Texto` to '#<PartNumber>' (or '#Outros' for custom sales handoff)
CREATE TABLE IF NOT EXISTS `Menu` (
    `idmenus` INT NOT NULL AUTO_INCREMENT,
    `Nome` VARCHAR(150) NOT NULL,
    `Nivel` INT NOT NULL,
    `ProximoNivel` INT NOT NULL DEFAULT 0,
    `Texto` TEXT NULL,
    `Ordem` INT NOT NULL DEFAULT 0,
    PRIMARY KEY (`idmenus`),
    KEY `idx_menu_nivel_ordem` (`Nivel`, `Ordem`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Hardware product families and gallery images
CREATE TABLE IF NOT EXISTS `familia` (
    `idfamilias` INT NOT NULL AUTO_INCREMENT,
    `nome` VARCHAR(150) NOT NULL,
    `url_img1` VARCHAR(500) NULL,
    `url_img2` VARCHAR(500) NULL,
    `url_img3` VARCHAR(500) NULL,
    PRIMARY KEY (`idfamilias`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Hardware catalog with regional/tax pricing matrix and technical reference text
CREATE TABLE IF NOT EXISTS `produto` (
    `IdProdutos` INT NOT NULL AUTO_INCREMENT,
    `PartNumber` VARCHAR(100) NOT NULL,
    `Descricao` TEXT NOT NULL,
    `ValorSC` DECIMAL(12, 2) NOT NULL DEFAULT 0.00,
    `ValorOutrosRevenda` DECIMAL(12, 2) NOT NULL DEFAULT 0.00,
    `ValorOutrosUsoConsumo` DECIMAL(12, 2) NOT NULL DEFAULT 0.00,
    `Difal` DECIMAL(12, 2) NOT NULL DEFAULT 0.00,
    `SugestaoET` TEXT NULL,
    `IdFamilia` INT NOT NULL,
    PRIMARY KEY (`IdProdutos`),
    UNIQUE KEY `uq_produto_partnumber` (`PartNumber`),
    CONSTRAINT `fk_produto_familia` FOREIGN KEY (`IdFamilia`) REFERENCES `familia` (`idfamilias`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Audit log of completed hardware recommendations and simulations
CREATE TABLE IF NOT EXISTS `advisor_result` (
    `id_advisor_result` INT NOT NULL AUTO_INCREMENT,
    `project_ID` VARCHAR(64) NULL,
    `ID_usuario` INT NULL,
    `ID_CNPJ` INT NULL,
    `ID_produto` INT NULL,
    `data_busca` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `cnpj` VARCHAR(20) NULL,
    `nome` VARCHAR(200) NULL,
    PRIMARY KEY (`id_advisor_result`),
    KEY `idx_advisor_result_date` (`data_busca`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
