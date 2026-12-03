-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Erstellungszeit: 26. Mrz 2026 um 10:10
-- Server-Version: 10.4.32-MariaDB
-- PHP-Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Datenbank: `easycar_db`
--

-- --------------------------------------------------------

--
-- Tabellenstruktur für Tabelle `buchungen`
--

CREATE TABLE `buchungen` (
  `buchung_id` int(11) NOT NULL,
  `fahrzeug_id` int(11) NOT NULL,
  `kunde_id` int(11) NOT NULL,
  `start_datum` date NOT NULL,
  `end_datum` date NOT NULL,
  `gesamtpreis` double NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Daten für Tabelle `buchungen`
--

INSERT INTO `buchungen` (`buchung_id`, `fahrzeug_id`, `kunde_id`, `start_datum`, `end_datum`, `gesamtpreis`) VALUES
(1, 1, 1, '2025-12-28', '2025-12-30', 100),
(2, 2, 2, '2024-12-26', '2024-12-29', 360),
(3, 1, 1, '2025-12-31', '2026-01-01', 100),
(4, 2, 2, '2025-12-31', '2026-01-01', 240),
(5, 3, 3, '2025-12-31', '2026-01-01', 120),
(6, 3, 2, '2026-01-01', '2026-01-02', 120),
(7, 4, 3, '2026-01-02', '2026-01-03', 0),
(8, 2, 2, '2026-01-03', '2026-01-06', 360),
(9, 6, 3, '2026-01-03', '2026-01-06', 360),
(10, 6, 4, '2026-01-03', '2026-01-06', 360);

-- --------------------------------------------------------

--
-- Tabellenstruktur für Tabelle `fahrzeuge`
--

CREATE TABLE `fahrzeuge` (
  `fahrzeug_id` int(11) NOT NULL,
  `marke` varchar(50) NOT NULL,
  `modell` varchar(50) NOT NULL,
  `mietpreis_pro_tag` double NOT NULL,
  `standort` varchar(100) NOT NULL,
  `beschreibung` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Daten für Tabelle `fahrzeuge`
--

INSERT INTO `fahrzeuge` (`fahrzeug_id`, `marke`, `modell`, `mietpreis_pro_tag`, `standort`, `beschreibung`) VALUES
(1, 'Toyota', 'Corolla', 50, 'Berlin', 'Ein komfortables Auto für den Stadtverkehr'),
(2, 'BMW', 'X5', 120, 'München', 'Luxus-SUV mit viel Platz'),
(3, 'Volkswagen', 'Golf', 60, 'Hamburg', 'Kompakter Wagen für Stadtfahrten'),
(4, 'Toyota', 'Yaris', 80, 'Berlin', 'für den Stadtverkehr gut geeignet'),
(5, 'Mercedes', 'Benz', 100, 'München', 'für lange Strecken geeignet'),
(6, 'Toyota', 'Qashkai', 90, 'München', 'komfortabel'),
(7, 'Mercedes', 'A-Klasse', 70, 'München', 'komfortabel'),
(8, 'Mercedes', 'Benz', 100, 'München', 'komfortabel'),
(9, 'Mercedes', 'Benz', 100, 'Berlin', 'komfortabel'),
(10, 'Mercedes', 'A-Klasse', 70, 'Berlin', 'komfortabel'),
(11, 'Mercedes', 'Benz', 100, 'Hamburg', 'komfortabel'),
(12, 'Mercedes', 'A-Klasse', 70, 'Hamburg', 'komfortabel'),
(13, 'BMW', 'X5', 120, 'Hamburg', 'komfortabel');

-- --------------------------------------------------------

--
-- Tabellenstruktur für Tabelle `kunden`
--

CREATE TABLE `kunden` (
  `kunde_id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `email` varchar(100) NOT NULL,
  `telefon` varchar(15) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Daten für Tabelle `kunden`
--

INSERT INTO `kunden` (`kunde_id`, `name`, `email`, `telefon`) VALUES
(1, 'Max Mustermann', 'max@example.com', '123456789'),
(2, 'Erika Musterfrau', 'erika@example.com', '987654321'),
(3, 'Erik Müller', 'müller@webt.de', '1234679'),
(4, 'Lisa Kastenholz', 'kastenholzlisa@gmailx.cm', '678902');

--
-- Indizes der exportierten Tabellen
--

--
-- Indizes für die Tabelle `buchungen`
--
ALTER TABLE `buchungen`
  ADD PRIMARY KEY (`buchung_id`),
  ADD KEY `fahrzeug_id` (`fahrzeug_id`),
  ADD KEY `kunde_id` (`kunde_id`);

--
-- Indizes für die Tabelle `fahrzeuge`
--
ALTER TABLE `fahrzeuge`
  ADD PRIMARY KEY (`fahrzeug_id`);

--
-- Indizes für die Tabelle `kunden`
--
ALTER TABLE `kunden`
  ADD PRIMARY KEY (`kunde_id`);

--
-- AUTO_INCREMENT für exportierte Tabellen
--

--
-- AUTO_INCREMENT für Tabelle `buchungen`
--
ALTER TABLE `buchungen`
  MODIFY `buchung_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT für Tabelle `fahrzeuge`
--
ALTER TABLE `fahrzeuge`
  MODIFY `fahrzeug_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT für Tabelle `kunden`
--
ALTER TABLE `kunden`
  MODIFY `kunde_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Constraints der exportierten Tabellen
--

--
-- Constraints der Tabelle `buchungen`
--
ALTER TABLE `buchungen`
  ADD CONSTRAINT `buchungen_ibfk_1` FOREIGN KEY (`fahrzeug_id`) REFERENCES `fahrzeuge` (`fahrzeug_id`),
  ADD CONSTRAINT `buchungen_ibfk_2` FOREIGN KEY (`kunde_id`) REFERENCES `kunden` (`kunde_id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
