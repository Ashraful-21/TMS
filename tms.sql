`-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Sep 26, 2025 at 09:51 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `tms`
--

-- --------------------------------------------------------

--
-- Table structure for table `bookings`
--

CREATE TABLE `bookings` (
  `BookingId` int(11) NOT NULL,
  `UserId` int(11) DEFAULT NULL,
  `TourId` int(11) DEFAULT NULL,
  `BookingDate` datetime NOT NULL,
  `Status` varchar(20) NOT NULL DEFAULT 'Pending',
  `NumberOfPeople` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `bookings`
--

INSERT INTO `bookings` (`BookingId`, `UserId`, `TourId`, `BookingDate`, `Status`, `NumberOfPeople`) VALUES
(7, 3, 1, '2025-09-27 01:04:40', 'Confirmed', 1);

-- --------------------------------------------------------

--
-- Table structure for table `tourcategories`
--

CREATE TABLE `tourcategories` (
  `CategoryId` int(11) NOT NULL,
  `CategoryName` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tourcategories`
--

INSERT INTO `tourcategories` (`CategoryId`, `CategoryName`) VALUES
(1, 'Daylong Tour'),
(2, 'Relax Trip'),
(3, 'Foreign Trip');

-- --------------------------------------------------------

--
-- Table structure for table `tours`
--

CREATE TABLE `tours` (
  `TourId` int(11) NOT NULL,
  `Title` varchar(200) NOT NULL,
  `Description` text NOT NULL,
  `Price` decimal(10,2) NOT NULL,
  `Duration` varchar(50) DEFAULT NULL,
  `Location` varchar(100) DEFAULT NULL,
  `ImageUrl` varchar(255) DEFAULT NULL,
  `CategoryId` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tours`
--

INSERT INTO `tours` (`TourId`, `Title`, `Description`, `Price`, `Duration`, `Location`, `ImageUrl`, `CategoryId`) VALUES
(1, 'Sundarbans Day Trip', 'Explore the majestic mangrove forests of the Sundarbans, a UNESCO World Heritage Site.', 3000.00, '1 Day', 'Khulna', '/images/sundarbans.jpg', 1),
(2, 'Sajek Valley Adventure', 'Witness the sea of clouds from the \"Roof of Rangamati\" in this stunning mountain valley.', 7500.00, '2 Days, 1 Night', 'Rangamati', '/images/sajek.jpg', 1),
(3, 'Cox\'s Bazar Beach Relaxation', 'Unwind on the longest natural sea beach in the world. Enjoy the sun, sand, and sea.', 12000.00, '3 Days, 2 Nights', 'Cox\'s Bazar', '/images/coxs-bazar.jpg', 2),
(4, 'Relax Trip', '\r\nThe Enchanting Hills of Bandarban: A 3-Day Adventure Tour\r\n\r\nWelcome to Bandarban, the heart of the Chittagong Hill Tracts! Prepare for an unforgettable journey into a land of mist-covered peaks, cascading waterfalls, and vibrant indigenous cultures.\r\n\r\n1. Destination Details: Bandarban, Bangladesh\r\nBandarban is one of the three hill districts in the southeastern part of Bangladesh, known for its breathtaking natural beauty and diverse ethnic communities.\r\n\r\nKey Highlights:\r\nTopography: Dominated by high hills, dense forests, and the winding Sangu River. It is home to some of the highest peaks in Bangladesh.\r\n\r\nCulture: A melting pot of indigenous communities, including the Marma, Mro, Tripura, Bawm, and Chakma, each with their distinct languages, clothing, and traditions.', 9000.00, '3 day 1 3 Night', 'Bandarban', '/images/sundarbans.jpg', 2);

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `UserId` int(11) NOT NULL,
  `FullName` varchar(100) NOT NULL,
  `Email` varchar(100) NOT NULL,
  `Username` varchar(50) NOT NULL,
  `Password` varchar(255) NOT NULL,
  `Role` varchar(20) NOT NULL DEFAULT 'Customer'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`UserId`, `FullName`, `Email`, `Username`, `Password`, `Role`) VALUES
(1, 'Admin User', 'admin@tms.com', 'admin', 'admin123', 'Admin'),
(2, 'ashraf', 'admin@gmail.com', 'ashraf', '12121212', 'Admin'),
(3, 'Sakib Hasnat', 'sakib@gmail.com', 'saskib21', '@@958958958@@', 'Customer'),
(5, 'aa', 'aa@gmail.com', 'aa21', '12345', 'Customer');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `bookings`
--
ALTER TABLE `bookings`
  ADD PRIMARY KEY (`BookingId`),
  ADD KEY `UserId` (`UserId`),
  ADD KEY `TourId` (`TourId`);

--
-- Indexes for table `tourcategories`
--
ALTER TABLE `tourcategories`
  ADD PRIMARY KEY (`CategoryId`);

--
-- Indexes for table `tours`
--
ALTER TABLE `tours`
  ADD PRIMARY KEY (`TourId`),
  ADD KEY `CategoryId` (`CategoryId`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`UserId`),
  ADD UNIQUE KEY `Email` (`Email`),
  ADD UNIQUE KEY `Username` (`Username`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `bookings`
--
ALTER TABLE `bookings`
  MODIFY `BookingId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `tourcategories`
--
ALTER TABLE `tourcategories`
  MODIFY `CategoryId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `tours`
--
ALTER TABLE `tours`
  MODIFY `TourId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `UserId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `bookings`
--
ALTER TABLE `bookings`
  ADD CONSTRAINT `bookings_ibfk_1` FOREIGN KEY (`UserId`) REFERENCES `users` (`UserId`),
  ADD CONSTRAINT `bookings_ibfk_2` FOREIGN KEY (`TourId`) REFERENCES `tours` (`TourId`);

--
-- Constraints for table `tours`
--
ALTER TABLE `tours`
  ADD CONSTRAINT `tours_ibfk_1` FOREIGN KEY (`CategoryId`) REFERENCES `tourcategories` (`CategoryId`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
