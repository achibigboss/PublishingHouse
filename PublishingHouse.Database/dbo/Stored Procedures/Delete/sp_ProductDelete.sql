create procedure sp_ProductDelete
@ProductId int
as
begin
	set nocount on;

	if not exists(select 1 from Product where ProductId = @ProductId and IsActive = 1)
	begin
		raiserror('product does not exists or is inactive',16,1)
		return 1
	end

	update Product
		set IsActive = 0,
			UpdateDate = GETDATE()
	where ProductId = @ProductId

	return 0;
end