-- NorionAdvisorApp - Sample Evaluation Seed Data
-- Run after database/schema.sql to test the full login -> quiz -> pricing flow locally.

USE `norion`;

-- Demo partner account (Password: Demo1234 — stored as PBKDF2-SHA256)
INSERT INTO `Usuario` (`idPessoas`, `nome`, `idEmpresas`, `Email`, `SenhaCalculadora`)
VALUES (1, 'Demo Partner', 100, 'demo@example.com', 'pbkdf2-sha256$100000$XnIfZgqSl94G5byUZ8OOpQ==$fJmtNZcLcbNAOo4tdmKl7c2j2TyTBalqVHaHHpavlQA=')
ON DUPLICATE KEY UPDATE `nome` = VALUES(`nome`), `SenhaCalculadora` = VALUES(`SenhaCalculadora`);

-- Demo companies (SC local + SP interstate with IE to exercise DIFAL / Resale branching)
INSERT INTO `empresa` (`ID_CNPJ`, `idEmpresas`, `NomeEmpresa`, `CNPJ`, `semIE?`, `sigla`)
VALUES
    (1, 100, 'Empresa Demo SC Ltda', '11222333000181', 0, 'SC'),
    (2, 100, 'Empresa Demo SP Ltda', '44555666000199', 0, 'SP')
ON DUPLICATE KEY UPDATE `NomeEmpresa` = VALUES(`NomeEmpresa`);

-- Sample product family
INSERT INTO `familia` (`idfamilias`, `nome`, `url_img1`, `url_img2`, `url_img3`)
VALUES (
    1,
    'Servidores Rack 1U',
    '/images/servidor_ambientado.png',
    '/images/servidor_ambientado.png',
    '/images/servidor_ambientado.png'
)
ON DUPLICATE KEY UPDATE `nome` = VALUES(`nome`);

-- Sample recommended product
INSERT INTO `produto` (
    `IdProdutos`,
    `PartNumber`,
    `Descricao`,
    `ValorSC`,
    `ValorOutrosRevenda`,
    `ValorOutrosUsoConsumo`,
    `Difal`,
    `SugestaoET`,
    `IdFamilia`
)
VALUES (
    1,
    'NRN-SRV-1U-DEMO',
    'Servidor Rack 1U Dual-Socket — 64 GB ECC, 2x 960 GB NVMe Enterprise',
    18500.00,
    17900.00,
    18900.00,
    1450.00,
    'Servidor padrão rack 1U com processador enterprise, 64 GB RAM ECC DDR5 e armazenamento NVMe redundante em RAID 1.',
    1
)
ON DUPLICATE KEY UPDATE `Descricao` = VALUES(`Descricao`);

-- Sample 2-step decision tree
INSERT INTO `Menu` (`idmenus`, `Nome`, `Nivel`, `ProximoNivel`, `Texto`, `Ordem`)
VALUES
    (1, 'Servidor Rack', 0, 1, 'Qual a carga de trabalho principal?', 1),
    (2, 'Projeto Personalizado', 0, 0, '#Outros', 2),
    (3, 'Virtualização / ERP', 1, 0, '#NRN-SRV-1U-DEMO', 1),
    (4, 'Outra Demanda', 1, 0, '#Outros', 2)
ON DUPLICATE KEY UPDATE `Texto` = VALUES(`Texto`);
