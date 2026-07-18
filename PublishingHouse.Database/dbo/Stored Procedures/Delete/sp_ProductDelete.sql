create procedure sp_ProductDelete
@Id int
as
begin
	set nocount on;

	if not exists(select 1 from Product where ProductId = @Id and IsActive = 1)
	begin
		raiserror('product does not exists or is inactive',16,1)
		return 1
	end

	update Product
		set IsActive = 0,
			UpdateDate = GETDATE()
	where ProductId = @Id

	return 0;
end