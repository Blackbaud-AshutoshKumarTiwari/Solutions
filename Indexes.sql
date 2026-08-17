CREATE NONCLUSTERED INDEX IX_Tickets_Status_Priority_CategoryId
ON Tickets
(
    Status,
    Priority,
    CategoryId
)
INCLUDE
(
    Title,
    Description,
    AssignedTo,
    CreatedBy,
    CreatedDate
);


CREATE NONCLUSTERED INDEX IX_Tickets_CreatedDate
ON Tickets
(
    CreatedDate DESC
);

