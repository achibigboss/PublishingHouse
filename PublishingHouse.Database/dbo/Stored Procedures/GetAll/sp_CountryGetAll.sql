create procedure sp_CountryGetAll
as
begin
	set nocount on;

	select *
	from Country

	return 0;
end