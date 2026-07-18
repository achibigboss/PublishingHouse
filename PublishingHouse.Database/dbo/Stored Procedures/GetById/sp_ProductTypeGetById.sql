create procedure sp_ProductTypeGetById
@Id int
as
begin
	set nocount on;

	if not exists (select 1 from ProductType where ProductTypeId = @Id)
	begin
		raiserror('ProductType does not exists',16,1)
		return 1
	end

	select *
	from ProductType
	where ProductTypeId = @Id

	return 0;
end