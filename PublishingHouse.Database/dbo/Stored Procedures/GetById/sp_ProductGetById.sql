create procedure sp_ProductGetById
@Id int
as
begin
	set nocount on;

	if not exists (select * from Product where ProductId = @Id and IsActive = 1)
	begin
		raiserror('Product does not exists or is inactive',16,1)
		return 1
	end

	select *
	from Product
	where ProductId = @Id

	return 0;
end