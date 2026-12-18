USE db88730;
CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;
CREATE TABLE `usuarios` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Nome` varchar(150) NOT NULL,
    `Email` varchar(150) NOT NULL,
    `SenhaHash` varchar(500) NOT NULL,
    `Telefone` varchar(20) NULL,
    `Perfil` int NOT NULL,
    `Ativo` tinyint(1) NOT NULL,
    `AceiteTermosEm` datetime(6) NULL,
    `CriadoEm` datetime(6) NOT NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `propriedades` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UsuarioId` int NOT NULL,
    `Nome` varchar(150) NOT NULL,
    `Municipio` varchar(100) NOT NULL,
    `Estado` varchar(2) NOT NULL,
    `AreaTotal` decimal(12,2) NOT NULL,
    `AreaConservacao` decimal(12,2) NOT NULL,
    `TipoPropriedade` varchar(100) NULL,
    `TipoVegetacao` varchar(100) NULL,
    `Ativo` tinyint(1) NOT NULL,
    `CriadoEm` datetime(6) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_propriedades_usuarios_UsuarioId` FOREIGN KEY (`UsuarioId`) REFERENCES `usuarios` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `projetos` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `PropriedadeId` int NOT NULL,
    `Nome` varchar(150) NOT NULL,
    `Descricao` varchar(2000) NULL,
    `Categoria` varchar(100) NOT NULL,
    `Status` int NOT NULL,
    `CriadoEm` datetime(6) NOT NULL,
    `AtualizadoEm` datetime(6) NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_projetos_propriedades_PropriedadeId` FOREIGN KEY (`PropriedadeId`) REFERENCES `propriedades` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `simulacoes` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `PropriedadeId` int NOT NULL,
    `AreaConsiderada` decimal(12,2) NOT NULL,
    `FatorCaptura` decimal(10,4) NOT NULL,
    `PeriodoAnos` int NOT NULL,
    `CarbonoEstimado` decimal(18,4) NOT NULL,
    `Metodologia` varchar(150) NOT NULL,
    `CriadoEm` datetime(6) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_simulacoes_propriedades_PropriedadeId` FOREIGN KEY (`PropriedadeId`) REFERENCES `propriedades` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `documentos` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `ProjetoId` int NOT NULL,
    `Nome` varchar(200) NOT NULL,
    `Tipo` varchar(100) NOT NULL,
    `Referencia` varchar(500) NULL,
    `CriadoEm` datetime(6) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_documentos_projetos_ProjetoId` FOREIGN KEY (`ProjetoId`) REFERENCES `projetos` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `historico_status` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `ProjetoId` int NOT NULL,
    `ResponsavelId` int NOT NULL,
    `StatusAnterior` int NOT NULL,
    `StatusNovo` int NOT NULL,
    `Observacao` varchar(1000) NULL,
    `CriadoEm` datetime(6) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_historico_status_projetos_ProjetoId` FOREIGN KEY (`ProjetoId`) REFERENCES `projetos` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_historico_status_usuarios_ResponsavelId` FOREIGN KEY (`ResponsavelId`) REFERENCES `usuarios` (`Id`) ON DELETE RESTRICT
);

CREATE INDEX `IX_documentos_ProjetoId` ON `documentos` (`ProjetoId`);

CREATE INDEX `IX_historico_status_ProjetoId` ON `historico_status` (`ProjetoId`);

CREATE INDEX `IX_historico_status_ResponsavelId` ON `historico_status` (`ResponsavelId`);

CREATE INDEX `IX_projetos_PropriedadeId` ON `projetos` (`PropriedadeId`);

CREATE INDEX `IX_propriedades_UsuarioId` ON `propriedades` (`UsuarioId`);

CREATE INDEX `IX_simulacoes_PropriedadeId` ON `simulacoes` (`PropriedadeId`);

CREATE UNIQUE INDEX `IX_usuarios_Email` ON `usuarios` (`Email`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261214190055_InitialCreate', '10.0.16');

COMMIT;

