create procedure sp_ProductTypeInsert
@Name nvarchar(50),
@ProductTypeId int output
as
begin
	set nocount on;

	insert into ProductType (Name) values (@Name)

	set @ProductTypeId = SCOPE_IDENTITY(); 
	return 0;
end