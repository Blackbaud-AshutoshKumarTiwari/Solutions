-- Create the stored procedure for searching tickets
CREATE PROCEDURE dbo.usp_SearchTickets
	@Status     VARCHAR(20) = NULL,
	@Priority   VARCHAR(20) = NULL,
	@CategoryID INT         = NULL,
	@AssignedTo VARCHAR(100) = NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		Id,
		Title,
		Description,
		Status,
		AssignedTo,
		CreatedBy,
		Priority,
		CategoryID,
		CreatedDate
	FROM Tickets
	WHERE (@Status     IS NULL OR Status = @Status)
	  AND (@Priority   IS NULL OR Priority = @Priority)
	  AND (@CategoryID IS NULL OR CategoryID = @CategoryID)
	  AND (@AssignedTo IS NULL OR AssignedTo = @AssignedTo)
	ORDER BY CreatedDate DESC;
END;
GO
