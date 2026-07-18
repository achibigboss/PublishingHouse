create procedure sp_CountryUpdate
@CountryId int,
@Name varchar(50)
as
begin
	set nocount on;

	if not exists (select 1 from Country where CountryId = @CountryId)
	begin
		raiserror('Country with Id does not exists',16,1)
		return 1
	end

	Update Country
		set Name = @Name,
		UpdateDate = GETDATE()
	where CountryId = @CountryId
	and Name != @Name

	return 0;
end