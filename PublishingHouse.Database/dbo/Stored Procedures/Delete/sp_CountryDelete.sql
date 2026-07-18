create procedure sp_CountryDelete
@CountryId int
as
begin
	set nocount on
		
	if not exists(select 1 from Country where CountryId = @CountryId)
	begin
		raiserror('Country does not exists', 16, 1)
		return 1
	end

	delete from Country
	where CountryId = @CountryId

	return 0
end