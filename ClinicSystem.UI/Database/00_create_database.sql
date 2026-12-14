/* =====================================================================
   Clinic Appointment and Patient Records System
   00_create_database.sql  -  creates the ClinicDB database

   Requires: SQL Server 2016 or later (Express, LocalDB or full edition).
   Run order: 00 -> 01 -> 02 -> 03 (see Database/README.md)
   ===================================================================== */
IF DB_ID(N'ClinicDB') IS NULL
    CREATE DATABASE ClinicDB;
GO
