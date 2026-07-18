create procedure sp_ProductTypeGetAll
as
begin
	set nocount on;

	select *
	from ProductType

	return 0;
end