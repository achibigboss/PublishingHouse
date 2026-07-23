create procedure sp_ProductPublish
@Id int
as
begin
	set nocount on;

	if not exists (select 1 from Product where ProductId = @Id)
	begin
		raiserror('product does not exists',16,1)
		return 1
	end

	if exists(select 1 from Product where ProductId = @Id and IsActive = 1)
	begin
		raiserror('product is already published',16,1)
		return 1
	end

	update Product
		set IsActive =1,
			UpdateDate = Getdate()
		where ProductId = @Id

	return 0;
end