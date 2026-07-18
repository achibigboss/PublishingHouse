create procedure sp_ProductTypeUpdate
@ProductTypeId int,
@Name nvarchar(50)
as
begin
	set nocount on;

	if not exists(select 1 from ProductType where ProductTypeId = @ProductTypeId)
	begin
		raiserror('ProductType does not exists',16,1)
		return 1
	end

	update ProductType
		set Name = @Name
	where ProductTypeId = @ProductTypeId 
	and Name != @Name

	return 0;
end