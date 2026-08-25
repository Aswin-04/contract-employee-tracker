USE CETDb;
GO

CREATE PROCEDURE SearchEmployees
	@SearchTerm NVARCHAR(50)
AS
BEGIN
	SELECT * 
	FROM Employees
	WHERE Employees.FullName LIKE '%' + @SearchTerm + '%'
		OR Employees.Company LIKE '%' + @SearchTerm + '%'
END;

