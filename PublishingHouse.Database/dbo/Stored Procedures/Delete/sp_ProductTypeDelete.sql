create procedure sp_ProductTypeDelete
@ProductTypeId int
as
begin
	set nocount on;

	if not exists (select 1 from ProductType where ProductTypeId = @ProductTypeId)
	begin
		raiserror('ProductType does not exists',16,1)
		return 1
	end

	delete from
	ProductType where
	ProductTypeId = @ProductTypeId

	return 0;
end