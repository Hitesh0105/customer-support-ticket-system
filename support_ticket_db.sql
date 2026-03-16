CREATE DATABASE SupportTicketDB;
USE SupportTicketDB;

-- Users Table
CREATE TABLE Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(200) NOT NULL,
    Role ENUM('User','Admin') NOT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE Users ADD IsActive BIT DEFAULT 1;

INSERT INTO Users (Username,Password,Role)
VALUES ('admin','admin123','Admin');

INSERT INTO Users (Username,Password,Role)
VALUES ('user','user123','User');

-- Tickets Table
CREATE TABLE Tickets (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TicketNumber VARCHAR(20) UNIQUE,
    Subject VARCHAR(200) NOT NULL,
    Description TEXT NOT NULL,
    Priority ENUM('Low','Medium','High') NOT NULL,
    Status ENUM('Open','InProgress','Closed') DEFAULT 'Open',
    CreatedBy INT NOT NULL,
    AssignedTo INT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (CreatedBy) REFERENCES Users(Id),
    FOREIGN KEY (AssignedTo) REFERENCES Users(Id)
);

-- TicketComments Table
CREATE TABLE TicketComments (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TicketId INT NOT NULL,
    Comment TEXT NOT NULL,
    CommentedBy INT NOT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (TicketId) REFERENCES Tickets(Id),
    FOREIGN KEY (CommentedBy) REFERENCES Users(Id)
);

-- TicketStatusHistory Table
CREATE TABLE TicketStatusHistory (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TicketId INT NOT NULL,
    OldStatus VARCHAR(20),
    NewStatus VARCHAR(20),
    UpdatedBy INT NOT NULL,
    UpdatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (TicketId) REFERENCES Tickets(Id),
    FOREIGN KEY (UpdatedBy) REFERENCES Users(Id)
);