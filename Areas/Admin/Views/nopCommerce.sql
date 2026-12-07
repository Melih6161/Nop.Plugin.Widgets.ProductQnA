SELECT * from dbo.Customer


SELECT * from dbo.CustomerPassword

SELECT c.Username, p.Password from dbo.Customer c LEFT JOIN dbo.CustomerPassword p on c.Id = p.CustomerId


SELECT * from dbo.Vendor