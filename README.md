
# BankTransaction
Databse:
CREATE DATABASE [sqldb-transaction-belgiumcentral]
GO
USE [sqldb-transaction-belgiumcentral]
GO
CREATE TABLE [Transactions](
Id INT IDENTITY (1,1) PRIMARY KEY,
CorrelationId NVARCHAR(50) NOT NULL,
TransactionDate DATETIME NOT NULL,
CurrentState NVARCHAR(20) NOT NULL,
Amount DECIMAL(18,2) NOT NULL,
SourceAccount NVARCHAR(50) NOT NULL,
DestinationAccount NVARCHAR(50) NOT NULL,
CustomerId INT NOT NULL
)
-- add some data
GO
INSERT INTO [Transactions](CorrelationId, TransactionDate, CurrentState, Amount, SourceAccount, DestinationAccount, CustomerId)
VALUES (NEWID(), GETDATE(), 'Pending', 500.00, 'Source', 'Destination', 1)
GO

# Balance
CREATE DATABASE [sqldb-balance-belgiumcentral]
GO
USE [sqldb-balance-belgiumcentral]
GO
CREATE TABLE [Balances](
 Id INT Identity (1,1) PRIMARY KEY,
 CorrelationId NVARCHAR(50) NOT NULL,
 BalanceDate DateTime NOT NULL,
 CurrentState NVARCHAR(20) NOT NULL,
 CustomerId INT NOT NULL
)
GO
INSERT INTO [Balances](CorrelationId, BalanceDate, CurrentState, CustomerId)
VALUES (NEWID(), GETDATE(), 'Approved', 1)
GO

# Transfer
CREATE DATABASE [sqldb-transfer-belgiumcentral]
GO
USE [sqldb-transfer-belgiumcentral]
GO
CREATE TABLE [Transfers](
 Id INT Identity (1,1) PRIMARY KEY,
 CorrelationId NVARCHAR(50) NOT NULL,
 TransferDate DATETIME NOT NULL,
 CurrentState NVARCHAR(20) NOT NULL,
 Amount DECIMAL(18,2) NOT NULL,
 SourceAccount NVARCHAR(50) NOT NULL,
 DestinationAccount NVARCHAR(50) NOT NULL,
 CustomerId INT NOT NULL
)
GO
INSERT INTO [Transfers](CorrelationId, TransferDate, CurrentState, Amount, SourceAccount, DestinationAccount, CustomerId)
VALUES (NEWID(), GETDATE(), 'Pending', 1500.75, 'Source', 'Destination', 1)
GO