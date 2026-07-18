create procedure sp_GenderDelete
@GenderId int
as
begin
	set nocount on;

	if not exists(select 1 from Gender where GenderId = @GenderId)
	begin
		raiserror('gender does not exists with this id')
		return 1
	end

	delete from Gender
	where GenderId = @GenderId

	return 0;
end