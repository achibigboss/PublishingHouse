create procedure sp_GenderUpdate
@GenderId int,
@GenderType char(1)
as
begin
	set nocount on;

	if not exists(select 1 from Gender where GenderId = @GenderId)
	begin
		raiserror('Gender does not exists',16,1)
		return 1
	end

	Update Gender
		set GenderType = @GenderType
	where GenderId = @GenderId
	and GenderType != @GenderType

	return 0;
end