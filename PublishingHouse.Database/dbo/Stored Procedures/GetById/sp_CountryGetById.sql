create procedure sp_CountryGetById
@Id int
as
begin
	set nocount on;

	if not exists (select 1 from Country where CountryId = @Id)
	begin
		raiserror('Country does not exists',16,1)
		return 1
	end

	select *
	from Country
	where CountryId = @Id

	return 0;
end