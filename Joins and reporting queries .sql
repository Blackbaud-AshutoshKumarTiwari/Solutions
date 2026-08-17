CREATE TABLE Tickets
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(4000) NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    AssignedTo NVARCHAR(100) NULL,
    CreatedDate DATETIME2 NOT NULL
);

INSERT INTO Tickets
(
    Title,
    Description,
    Status,
    AssignedTo,
    CreatedDate
)
VALUES
(
    'Login Issue',
    'User cannot login after password reset',
    'Open',
    NULL,
    GETDATE()
),
(
    'Network Issue',
    'Network connection is unstable',
    'Assigned',
    'Ashutosh',
    GETDATE()
),
(
    'Database Timeout',
    'Application timeout while fetching records',
    'Assigned',
    'Dev Khurana',
    GETDATE()
),
(
    'Email Not Working',
    'Unable to send email notifications',
    'Closed',
    'Bhagyalaxmi Jogi',
    GETDATE()
),
(
    'Password Reset Problem',
    'Password reset link is not working',
    'Open',
    NULL,
    GETDATE()
);
select * from Tickets

CREATE TABLE Comments
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    TicketId INT NOT NULL,

    CommentText NVARCHAR(1000) NOT NULL,

    CreatedDate DATETIME2 NOT NULL,

    CONSTRAINT FK_Comments_Tickets
        FOREIGN KEY (TicketId)
        REFERENCES Tickets(Id)
);
INSERT INTO Comments
(
    TicketId,
    CommentText,
    CreatedDate
)
VALUES
(
    1,
    'User reported login issue.',
    GETDATE()
),
(
    1,
    'Password reset link sent.',
    GETDATE()
),
(
    1,
    'Issue resolved successfully.',
    GETDATE()
);
select * from Comments

INSERT INTO Comments
(
    TicketId,
    CommentText,
    CreatedDate
)
VALUES
(
    2,
    'Ticket created by support team.',
    GETDATE()
),
(
    2,
    'Waiting for customer response.',
    GETDATE()
);
